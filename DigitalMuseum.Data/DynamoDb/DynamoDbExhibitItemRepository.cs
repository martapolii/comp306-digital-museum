using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using DigitalMuseum.Data.Models;
using DigitalMuseum.Data.Repositories;
using static DigitalMuseum.Data.DynamoDb.AttributeMap;

namespace DigitalMuseum.Data.DynamoDb;

// Stores exhibit items in a DynamoDB table keyed by "ExhibitId" (partition key) and "Id" (sort key).
// Every lookup uses both, so an item asked for under the wrong exhibit is simply not found.
// Same interface as the in-memory ExhibitItemRepository, so ExhibitItemsController works the same with either one.
public class DynamoDbExhibitItemRepository : IExhibitItemRepository
{
    private const string ItemExists = "attribute_exists(ExhibitId) AND attribute_exists(Id)";
    private const string ItemIsNew = "attribute_not_exists(ExhibitId) AND attribute_not_exists(Id)";

    private readonly IAmazonDynamoDB _db;
    private readonly string _table;

    public DynamoDbExhibitItemRepository(IAmazonDynamoDB db, DynamoDbSettings settings)
    {
        _db = db;
        _table = settings.ExhibitItemsTable;
    }

    // 1. GET all items for one exhibit (a query reads only that exhibit's items, page by page)
    public async Task<IReadOnlyList<ExhibitItem>> GetByExhibitAsync(string exhibitId)
    {
        var items = new List<ExhibitItem>();
        Dictionary<string, AttributeValue>? lastKey = null;

        do
        {
            var response = await _db.QueryAsync(new QueryRequest
            {
                TableName = _table,
                KeyConditionExpression = "ExhibitId = :exhibitId",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue> { [":exhibitId"] = Text(exhibitId) },
                ExclusiveStartKey = lastKey
            });
            items.AddRange((response.Items ?? []).Select(FromItem));
            lastKey = response.LastEvaluatedKey;
        }
        while (lastKey is not null && lastKey.Count > 0); // more pages to read

        return items;
    }

    // 2. GET a specific item by Id within an exhibit
    public async Task<ExhibitItem?> GetByIdAsync(string exhibitId, string id)
    {
        var response = await _db.GetItemAsync(new GetItemRequest { TableName = _table, Key = KeyOf(exhibitId, id) });
        return IsMissing(response.Item) ? null : FromItem(response.Item);
    }

    // 3. AddAsync - saves a new item only if that Id is not taken in the exhibit yet (POST)
    public Task<bool> AddAsync(ExhibitItem item) => PutAsync(item, ItemIsNew);

    // 4. ReplaceAsync - replaces the title & description of an item that already exists in the same exhibit (PUT).
    // Only these two fields are written, so the item keeps its ImageKey, like the in-memory repository.
    public async Task<bool> ReplaceAsync(ExhibitItem item)
    {
        try
        {
            await _db.UpdateItemAsync(new UpdateItemRequest
            {
                TableName = _table,
                Key = KeyOf(item.ExhibitId, item.Id),
                UpdateExpression = "SET #title = :title, #description = :description",
                ExpressionAttributeNames = new Dictionary<string, string> { ["#title"] = "Title", ["#description"] = "Description" },
                ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                {
                    [":title"] = Text(item.Title),
                    [":description"] = Text(item.Description)
                },
                ConditionExpression = ItemExists
            });
            return true;
        }
        catch (ConditionalCheckFailedException)
        {
            return false;
        }
    }

    // 5. PatchAsync - reads the current item, applies the changes & saves it back (PATCH)
    public async Task<bool> PatchAsync(string exhibitId, string id, Func<ExhibitItem, ExhibitItem> applyChanges)
    {
        var current = await GetByIdAsync(exhibitId, id);
        return current is not null && await PutAsync(applyChanges(current), ItemExists);
    }

    // 6. DELETE an item by Id within an exhibit (false if it doesn't exist there)
    public async Task<bool> DeleteAsync(string exhibitId, string id)
    {
        try
        {
            await _db.DeleteItemAsync(new DeleteItemRequest
            {
                TableName = _table,
                Key = KeyOf(exhibitId, id),
                ConditionExpression = ItemExists
            });
            return true;
        }
        catch (ConditionalCheckFailedException)
        {
            return false;
        }
    }

    // writes the item if the condition holds; returns false instead of throwing when it doesn't
    private async Task<bool> PutAsync(ExhibitItem item, string condition)
    {
        try
        {
            await _db.PutItemAsync(new PutItemRequest { TableName = _table, Item = ToItem(item), ConditionExpression = condition });
            return true;
        }
        catch (ConditionalCheckFailedException)
        {
            return false;
        }
    }

    private static Dictionary<string, AttributeValue> KeyOf(string exhibitId, string id) => new()
    {
        ["ExhibitId"] = Text(exhibitId),
        ["Id"] = Text(id)
    };

    private static Dictionary<string, AttributeValue> ToItem(ExhibitItem item)
    {
        var attributes = new Dictionary<string, AttributeValue>
        {
            ["ExhibitId"] = Text(item.ExhibitId),
            ["Id"] = Text(item.Id),
            ["Title"] = Text(item.Title),
            ["Description"] = Text(item.Description)
        };

        // the S3 path of the item's image, saved only when the item has one
        if (!string.IsNullOrEmpty(item.ImageKey))
        {
            attributes["ImageKey"] = Text(item.ImageKey);
        }

        return attributes;
    }

    private static ExhibitItem FromItem(Dictionary<string, AttributeValue> item) => new()
    {
        Id = GetText(item, "Id"),
        ExhibitId = GetText(item, "ExhibitId"),
        Title = GetText(item, "Title"),
        Description = GetText(item, "Description"),
        ImageKey = item.ContainsKey("ImageKey") ? GetText(item, "ImageKey") : null
    };
}
