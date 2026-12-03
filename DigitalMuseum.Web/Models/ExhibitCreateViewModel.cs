using System.ComponentModel.DataAnnotations;

namespace DigitalMuseum.Web.Models;

public class ExhibitCreateViewModel // form model for creating a new exhibit
{
    // API will auto-generate the ID, & curators will fill in the below fields
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;
}