namespace DigitalMuseum.Api.DTOs
{
    public class ExhibitItemPatchDto // holds the fields the client wants to update in a PATCH request
    {
        // all fields are optional. a null value = keep the existing value
        public string? Title { get; set; }
        public string? Description { get; set; }

    }
}
