using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using DigitalMuseum.Data.Models;
using DigitalMuseum.Data.Repositories;
using static DigitalMuseum.Data.DynamoDb.AttributeMap;

namespace DigitalMuseum.Data.DynamoDb;

// Stores exhibits in a DynamoDB table with the key "Id". Same interface as the in-memory ExhibitRepository,
// so ExhibitsController works the same with either one.
public class DynamoDbExhibitRepository : IExhibitRepository
{
    private readonly IAmazonDynamoDB _db;
    private readonly string _table;

    public DynamoDbExhibitRepository(IAmazonDynamoDB db, DynamoDbSettings settings)
    {
        _db = db;
        _table = settings.ExhibitsTable;
    }

    // 1. GET all exhibits (a scan reads the table page by page)
    public async Task<IReadOnlyList<Exhibit>> GetAllAsync()
    {
        var exhibits = new List<Exhibit>();
        Dictionary<string, AttributeValue>? lastKey = null;

        do
        {
            var response = await _db.ScanAsync(new ScanRequest { TableName = _table, ExclusiveStartKey = lastKey });
            exhibits.AddRange((response.Items ?? []).Select(FromItem));
            lastKey = response.LastEvaluatedKey;
        }
        while (lastKey is not null && lastKey.Count > 0); // more pages to read

        return exhibits;
    }

    // 2. GET a specific exhibit by Id
    public async Task<Exhibit?> GetByIdAsync(string id)
    {
        var response = await _db.GetItemAsync(new GetItemRequest { TableName = _table, Key = KeyOf(id) });
        return IsMissing(response.Item) ? null : FromItem(response.Item);
    }

    // 3. AddAsync - saves a new exhibit only if the Id is not taken yet (POST)
    public Task<bool> AddAsync(Exhibit exhibit) => PutAsync(exhibit, "attribute_not_exists(Id)");

    // 4. ReplaceAsync - replaces an exhibit only if it already exists (PUT)
    public Task<bool> ReplaceAsync(Exhibit exhibit) => PutAsync(exhibit, "attribute_exists(Id)");

    // 5. PatchAsync - reads the current exhibit, applies the changes & saves it back (PATCH)
    public async Task<bool> PatchAsync(string id, Func<Exhibit, Exhibit> applyChanges)
    {
        var current = await GetByIdAsync(id);
        return current is not null && await PutAsync(applyChanges(current), "attribute_exists(Id)");
    }

    // 6. DELETE an exhibit by Id (false if it doesn't exist)
    public async Task<bool> DeleteAsync(string id)
    {
        try
        {
            await _db.DeleteItemAsync(new DeleteItemRequest
            {
                TableName = _table,
                Key = KeyOf(id),
                ConditionExpression = "attribute_exists(Id)"
            });
            return true;
        }
        catch (ConditionalCheckFailedException)
        {
            return false;
        }
    }

    // writes the exhibit if the condition holds; returns false instead of throwing when it doesn't
    private async Task<bool> PutAsync(Exhibit exhibit, string condition)
    {
        try
        {
            await _db.PutItemAsync(new PutItemRequest { TableName = _table, Item = ToItem(exhibit), ConditionExpression = condition });
            return true;
        }
        catch (ConditionalCheckFailedException)
        {
            return false;
        }
    }

    private static Dictionary<string, AttributeValue> KeyOf(string id) => new() { ["Id"] = Text(id) };

    private static Dictionary<string, AttributeValue> ToItem(Exhibit exhibit) => new()
    {
        ["Id"] = Text(exhibit.Id),
        ["Name"] = Text(exhibit.Name),
        ["Subject"] = Text(exhibit.Subject),
        ["Description"] = Text(exhibit.Description)
    };

    private static Exhibit FromItem(Dictionary<string, AttributeValue> item) => new()
    {
        Id = GetText(item, "Id"),
        Name = GetText(item, "Name"),
        Subject = GetText(item, "Subject"),
        Description = GetText(item, "Description")
    };
}
