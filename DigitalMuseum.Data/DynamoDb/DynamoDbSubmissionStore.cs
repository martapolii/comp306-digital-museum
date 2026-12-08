using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using DigitalMuseum.Data.Models;
using DigitalMuseum.Data.Repositories;
using static DigitalMuseum.Data.DynamoDb.AttributeMap;

namespace DigitalMuseum.Data.DynamoDb;

// Stores submissions in a DynamoDB table with the key "Reference".
// SubmissionRepository and SubmissionsController call the store synchronously, so each call waits for
// DynamoDB here. ASP.NET Core has no synchronization context, so waiting like this does not deadlock.
public class DynamoDbSubmissionStore : ISubmissionStore
{
    private readonly IAmazonDynamoDB _db;
    private readonly string _table;

    public DynamoDbSubmissionStore(IAmazonDynamoDB db, DynamoDbSettings settings)
    {
        _db = db;
        _table = settings.SubmissionsTable;
    }

    // saves a new submission, or replaces the one with the same Reference
    public void Save(Submission submission)
    {
        _db.PutItemAsync(new PutItemRequest { TableName = _table, Item = ToItem(submission) }).GetAwaiter().GetResult();
    }

    // reads the whole table page by page
    public Submission[] GetAll()
    {
        var submissions = new List<Submission>();
        Dictionary<string, AttributeValue>? lastKey = null;

        do
        {
            var response = _db.ScanAsync(new ScanRequest { TableName = _table, ExclusiveStartKey = lastKey }).GetAwaiter().GetResult();
            submissions.AddRange((response.Items ?? []).Select(FromItem));
            lastKey = response.LastEvaluatedKey;
        }
        while (lastKey is not null && lastKey.Count > 0); // more pages to read

        return submissions.ToArray();
    }

    public Submission? Find(string reference)
    {
        var response = _db.GetItemAsync(new GetItemRequest { TableName = _table, Key = KeyOf(reference) }).GetAwaiter().GetResult();
        return IsMissing(response.Item) ? null : FromItem(response.Item);
    }

    // false if there was no submission with this Reference
    public bool Remove(string reference)
    {
        try
        {
            _db.DeleteItemAsync(new DeleteItemRequest
            {
                TableName = _table,
                Key = KeyOf(reference),
                ConditionExpression = "attribute_exists(#reference)",
                ExpressionAttributeNames = new Dictionary<string, string> { ["#reference"] = "Reference" }
            }).GetAwaiter().GetResult();
            return true;
        }
        catch (ConditionalCheckFailedException)
        {
            return false;
        }
    }

    private static Dictionary<string, AttributeValue> KeyOf(string reference) => new() { ["Reference"] = Text(reference) };

    private static Dictionary<string, AttributeValue> ToItem(Submission submission) => new()
    {
        ["Reference"] = Text(submission.Reference),
        ["ExhibitId"] = Text(submission.ExhibitId),
        ["Title"] = Text(submission.Title),
        ["Description"] = Text(submission.Description),
        ["Status"] = Text(submission.Status)
    };

    private static Submission FromItem(Dictionary<string, AttributeValue> item) => new()
    {
        Reference = GetText(item, "Reference"),
        ExhibitId = GetText(item, "ExhibitId"),
        Title = GetText(item, "Title"),
        Description = GetText(item, "Description"),
        Status = GetText(item, "Status")
    };
}
