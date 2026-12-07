namespace DigitalMuseum.Api.DTOs
{
    public class ExhibitItemDto // defines the fields returned by GET & successful POST requests (201)
    {
        public string Id { get; set; } = string.Empty;
        public string ExhibitId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }
}
