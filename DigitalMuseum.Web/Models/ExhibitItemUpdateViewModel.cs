using System.ComponentModel.DataAnnotations;

namespace DigitalMuseum.Web.Models;

public class ExhibitItemUpdateViewModel // form model for editing an existing exhibit item
{
    public string Id { get; set; } = string.Empty; // added properties so the view can build the form's URL
    public string ExhibitId { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;
}
