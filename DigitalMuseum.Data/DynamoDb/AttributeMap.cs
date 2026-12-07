using Amazon.DynamoDBv2.Model;

namespace DigitalMuseum.Data.DynamoDb;

// Small helpers to read and write the text fields of a DynamoDB item.
internal static class AttributeMap
{
    // a text attribute for an item
    public static AttributeValue Text(string value) => new() { S = value };

    // reads a text attribute, or an empty string if the item doesn't have it
    public static string GetText(Dictionary<string, AttributeValue> item, string name)
    {
        return item.TryGetValue(name, out var value) && value.S is not null ? value.S : string.Empty;
    }

    // DynamoDB returns no item (null or empty) when the key doesn't exist
    public static bool IsMissing(Dictionary<string, AttributeValue>? item) => item is null || item.Count == 0;
}
