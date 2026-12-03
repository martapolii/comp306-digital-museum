using System.ComponentModel.DataAnnotations;

namespace DigitalMuseum.Api.DTOs
{
    public class ExhibitCreateDto // describes what the client sends when creating an exhibit (POST)
    {
        // only 3 fields because the API will generate the Id

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

    }
}



