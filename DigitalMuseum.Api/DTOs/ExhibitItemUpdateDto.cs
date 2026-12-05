using System.ComponentModel.DataAnnotations;

namespace DigitalMuseum.Api.DTOs
{
    public class ExhibitItemUpdateDto // holds the required fields for replacing/updating an existing exhibit item (PUT)
    {
        // no exhibit Id field, so a PUT can't move the item to another exhibit

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

    }
}
