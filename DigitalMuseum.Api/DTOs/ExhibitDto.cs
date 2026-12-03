namespace DigitalMuseum.Api.DTOs
{
    public class ExhibitDto // defines the fields the clients recieve (what the API returns) (GET)
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
  