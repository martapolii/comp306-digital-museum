using Amazon.DynamoDBv2;
using Amazon.Runtime;

namespace DigitalMuseum.Data.DynamoDb;

// Creates the DynamoDB client from the settings and the standard AWS environment variables.
public static class DynamoDbClientFactory
{
    public static IAmazonDynamoDB Create(DynamoDbSettings settings)
    {
        var config = new AmazonDynamoDBConfig();

        if (string.IsNullOrWhiteSpace(settings.ServiceUrl))
        {
            return new AmazonDynamoDBClient(config); // AWS: keys and region come from AWS_ACCESS_KEY_ID, AWS_SECRET_ACCESS_KEY and AWS_REGION
        }

        // DynamoDB Local (for testing): talk to the local address instead of AWS
        config.ServiceURL = settings.ServiceUrl;
        config.AuthenticationRegion = Environment.GetEnvironmentVariable("AWS_REGION") ?? "us-east-1";

        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AWS_ACCESS_KEY_ID")))
        {
            return new AmazonDynamoDBClient(new BasicAWSCredentials("local", "local"), config); // DynamoDB Local accepts any keys
        }

        return new AmazonDynamoDBClient(config);
    }
}
