namespace DigitalMuseum.Api.DTOs
{
    public class ExhibitPatchDto // holds the fields the client wants to update in a PATCH request
    {
        // all fields are optional. a null value = keep the existing value
        public string? Name { get; set; }
        public string? Subject { get; set; }
        public string? Description { get; set; }

    }
}
