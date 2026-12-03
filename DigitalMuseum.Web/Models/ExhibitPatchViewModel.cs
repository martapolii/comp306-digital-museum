using System.ComponentModel.DataAnnotations;

namespace DigitalMuseum.Web.Models;

public class ExhibitPatchViewModel // form model for quick-editing an existing exhibit (fields are not required & have been made nullable, with no default value)
{
    public string Id { get; set; } = string.Empty; // added property so the view can build the form's URL

    public string? Name { get; set; } 

    public string? Subject { get; set; } 

    public string? Description { get; set; } 
}