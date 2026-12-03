using AutoMapper;
using DigitalMuseum.Api.DTOs;
using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Api.Profiles;

// AutoMapper profile - tells AutoMapper how to turn an Exhibit from your repository into an ExhibitDto for the API response 
public class ExhibitProfile : Profile
{
    public ExhibitProfile()
    {
        // Retrieves exhibit info for the client (controller gets Exhibit from repo > copies fields to a ExhibitDto > sends to client as JSON)
        CreateMap<Exhibit, ExhibitDto>(); // registers the mapping

        // This mapping goes the other way (takes the clients input > turns it into an Exhibit > API assigns it an Id & saves it)
        CreateMap<ExhibitCreateDto, Exhibit>() 
            .ForMember(exhibit => exhibit.Id, options => options.Ignore());

        // same as above, but updates/replaces the info for an existing exhibit
        CreateMap<ExhibitUpdateDto, Exhibit>()
            .ForMember(exhibit => exhibit.Id, options => options.Ignore());
    }
}