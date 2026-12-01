namespace DigitalMuseum.Data.Models;

public class Submission
{
    public string Reference { get; set; } = string.Empty;
    public string ExhibitId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
}