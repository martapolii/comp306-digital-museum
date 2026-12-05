using System.ComponentModel.DataAnnotations;

namespace DigitalMuseum.Api.DTOs
{
    public class ExhibitItemCreateDto // describes what the client sends when creating an exhibit item (POST)
    {
        // only 2 fields because the route supplies the exhibit Id & the API will generate the item Id

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

    }
}
