using System.ComponentModel.DataAnnotations;

namespace DigitalMuseum.Web.Models;

public class ExhibitUpdateViewModel // form model for editing an existing exhibit
{
    public string Id { get; set; } = string.Empty; // added property so the view can build the form's URL

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;
}