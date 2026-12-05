using System.ComponentModel.DataAnnotations;

namespace DigitalMuseum.Web.Models;

public class ExhibitItemCreateViewModel // form model for creating a new item in an exhibit
{
    public string ExhibitId { get; set; } = string.Empty; // the exhibit the curator is managing, so the view can build the form's URL

    // API will auto-generate the item ID, & curators will fill in the below fields
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;
}
