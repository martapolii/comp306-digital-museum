using AutoMapper;
using DigitalMuseum.Api.DTOs;
using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Api.Profiles;

// AutoMapper profile - tells AutoMapper how to turn an ExhibitItem from the repository into an ExhibitItemDto for the API response
public class ExhibitItemProfile : Profile
{
    public ExhibitItemProfile()
    {
        // maps an exhibit item to the response DTO used by GET and POST
        CreateMap<ExhibitItem, ExhibitItemDto>() // registers the mapping
            .ForMember(item => item.ImageUrl, options => options.Ignore());

        // Create - This mapping goes the other way (maps POST request fields to an item & the controller sets the Ids)
        CreateMap<ExhibitItemCreateDto, ExhibitItem>()
            .ForMember(item => item.Id, options => options.Ignore())
            .ForMember(item => item.ExhibitId, options => options.Ignore())
            .ForMember(item => item.ImageKey, options => options.Ignore());

        // Update - same as above, but updates/replaces the info for an existing item (maps PUT request fields to an item & the controller sets the Ids from the route)
        CreateMap<ExhibitItemUpdateDto, ExhibitItem>()
            .ForMember(item => item.Id, options => options.Ignore())
            .ForMember(item => item.ExhibitId, options => options.Ignore())
            .ForMember(item => item.ImageKey, options => options.Ignore());
    }
}
