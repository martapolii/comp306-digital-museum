namespace DigitalMuseum.Data.Models
{
    // Exhibit Item Model Class - an individual artifact, artwork, or specimen inside an exhibit
    public class ExhibitItem
    {
        public string Id { get; set; } = string.Empty;
        public string ExhibitId { get; set; } = string.Empty; // the exhibit this item belongs to
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageKey { get; set; } // the objects path inside S3
    }
}
