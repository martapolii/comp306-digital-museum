namespace DigitalMuseum.Web.Models
{
    public class ExhibitViewModel // web app will use this class to read the JSON returned by the API
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
