using AutoMapper;
using Remp.Service.DTOs;
using Remp.Models.Entities;

namespace Remp.Service.Mappers;

public class AuthMappingProfile : Profile
{
    public AuthMappingProfile()
    {
        CreateMap<User, RegisterResponseDto>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Agent!.AgentFirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Agent!.AgentLastName))
            .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Agent!.CompanyName));
    }
}
