using AutoMapper;
using Remp.Models.Entities;
using Remp.Service.DTOs;

namespace Remp.Service.Mappers;

public class AgentMappingProfile : Profile
{
    public AgentMappingProfile()
    {
        CreateMap<Agent, AgentSummaryResponseDto>()
            .ForMember(d => d.FirstName, o => o.MapFrom(s => s.AgentFirstName))
            .ForMember(d => d.LastName, o => o.MapFrom(s => s.AgentLastName));
    }
}
