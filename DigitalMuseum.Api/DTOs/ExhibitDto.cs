namespace DigitalMuseum.Api.DTOs
{
    public class ExhibitDto // defines the fields the returned by GET & successful POST requests (201)
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
  