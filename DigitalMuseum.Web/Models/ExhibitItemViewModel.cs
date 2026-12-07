namespace DigitalMuseum.Web.Models
{
    public class ExhibitItemViewModel // web app will use this class to read the exhibit item JSON returned by the API
    {
        public string Id { get; set; } = string.Empty;
        public string ExhibitId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }
}
