using AutoMapper;
using DigitalMuseum.Api.DTOs;
using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Api.Profiles;

// AutoMapper profile - tells AutoMapper how to turn an Exhibit from your repository into an ExhibitDto for the API response 
public class ExhibitProfile : Profile
{
    public ExhibitProfile()
    {
        // maps an exhibit to the response DTO used by GET and POST
        CreateMap<Exhibit, ExhibitDto>(); // registers the mapping

        // This mapping goes the other way (maps POST request fields to an exhibit & the controller generates the ID)
        CreateMap<ExhibitCreateDto, Exhibit>() 
            .ForMember(exhibit => exhibit.Id, options => options.Ignore());

        // same as above, but updates/replaces the info for an existing exhibit (maps PUT request fields to an exhibit & the controller sets the ID from the route)
        CreateMap<ExhibitUpdateDto, Exhibit>()
            .ForMember(exhibit => exhibit.Id, options => options.Ignore());
    }
}