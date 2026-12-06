using AutoMapper;
using DigitalMuseum.Api.Controllers;
using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Api.Profiles;

public class SubmissionProfile : Profile
{
    public SubmissionProfile()
    {
        CreateMap<Submission, SubmissionStatusResponse>();
        CreateMap<Submission, SubmissionListItemResponse>();
    }
}