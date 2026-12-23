using AutoMapper;
using Remp.Models.Entities;
using Remp.Service.DTOs;

namespace Remp.Service.Mappers;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<User, UserProfileResponseDto>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Agent!.AgentFirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Agent!.AgentLastName))
            .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src =>
                src.Agent != null ? src.Agent.CompanyName : src.PhotographyCompany!.PhotographyCompanyName))
            .ForMember(dest => dest.Role, opt => opt.Ignore());
    }

}
