using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace DigitalMuseum.Data.DynamoDb;

// Creates the museum tables when they don't exist yet, so a new AWS account or DynamoDB Local works right away.
public static class DynamoDbTableSetup
{
    public static async Task CreateMissingTablesAsync(IAmazonDynamoDB db, DynamoDbSettings settings)
    {
        // Exhibits: one item per exhibit, found by its Id
        await CreateTableAsync(db, settings.ExhibitsTable, partitionKey: "Id");

        // ExhibitItems: items are grouped by the exhibit they belong to, then found by their own Id
        await CreateTableAsync(db, settings.ExhibitItemsTable, partitionKey: "ExhibitId", sortKey: "Id");

        // Submissions: one item per submission, found by its Reference
        await CreateTableAsync(db, settings.SubmissionsTable, partitionKey: "Reference");
    }

    // creates a table with the given key(s) if it is missing, then waits until it is ready to use
    private static async Task CreateTableAsync(IAmazonDynamoDB db, string table, string partitionKey, string? sortKey = null)
    {
        var existing = await db.ListTablesAsync(new ListTablesRequest());
        if (existing.TableNames?.Contains(table) == true)
        {
            return;
        }

        var keys = new List<KeySchemaElement> { new(partitionKey, KeyType.HASH) };
        var attributes = new List<AttributeDefinition> { new(partitionKey, ScalarAttributeType.S) };

        if (sortKey is not null)
        {
            keys.Add(new KeySchemaElement(sortKey, KeyType.RANGE));
            attributes.Add(new AttributeDefinition(sortKey, ScalarAttributeType.S));
        }

        await db.CreateTableAsync(new CreateTableRequest
        {
            TableName = table,
            KeySchema = keys,
            AttributeDefinitions = attributes,
            BillingMode = BillingMode.PAY_PER_REQUEST // pay only for what is used, no capacity to manage
        });

        // AWS takes a few seconds to create a table; DynamoDB Local is ready at once
        while ((await db.DescribeTableAsync(table)).Table.TableStatus != TableStatus.ACTIVE)
        {
            await Task.Delay(1000);
        }
    }
}
