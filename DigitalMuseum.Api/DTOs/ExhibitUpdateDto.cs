using System.ComponentModel.DataAnnotations;

namespace DigitalMuseum.Api.DTOs
{
    public class ExhibitUpdateDto // updates/replaces the fields of an existing exhibit (POST)
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

    }
}
