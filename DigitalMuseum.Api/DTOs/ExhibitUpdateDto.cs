using System.ComponentModel.DataAnnotations;

namespace DigitalMuseum.Api.DTOs
{
    public class ExhibitUpdateDto // holds the required fields for replacing/updating an existing exhibit (PUT)
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

    }
}
