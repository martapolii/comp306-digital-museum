namespace DigitalMuseum.Web.Models;

public class ExhibitItemPatchViewModel // form model for quick-editing an existing exhibit item (fields are not required & have been made nullable, with no default value)
{
    public string Id { get; set; } = string.Empty; // added properties so the view can build the form's URL
    public string ExhibitId { get; set; } = string.Empty;

    public string? Title { get; set; }

    public string? Description { get; set; }
}
