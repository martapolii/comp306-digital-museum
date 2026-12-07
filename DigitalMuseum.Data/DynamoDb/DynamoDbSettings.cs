namespace DigitalMuseum.Data.DynamoDb;

// Settings for storing the museum data in Amazon DynamoDB (read from the "DynamoDb" section of appsettings.json).
// Every value can be overridden with an environment variable, for example DynamoDb__ExhibitsTable.
// AWS keys are never stored here: the AWS SDK reads them from the standard environment variables
// AWS_ACCESS_KEY_ID, AWS_SECRET_ACCESS_KEY and AWS_REGION.
public class DynamoDbSettings
{
    public const string SectionName = "DynamoDb";

    public string ExhibitsTable { get; set; } = "Exhibits";
    public string ExhibitItemsTable { get; set; } = "ExhibitItems";
    public string SubmissionsTable { get; set; } = "Submissions";

    // Leave empty to use AWS. Set it (for example http://localhost:8000) to use DynamoDB Local for testing.
    public string ServiceUrl { get; set; } = string.Empty;
}
