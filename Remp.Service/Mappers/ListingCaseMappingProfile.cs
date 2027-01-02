using AutoMapper;
using Remp.Models.Entities;
using Remp.Service.DTOs;

namespace Remp.Service.Mappers;

public class ListingCaseMappingProfile : Profile
{
    public ListingCaseMappingProfile()
    {
        CreateMap<CreateListingCaseRequestDto, ListingCase>();
        CreateMap<ListingCase, ListingCaseResponseDto>();
        CreateMap<MediaAsset, MediaAssetResponseDto>();

        CreateMap<AgentListingCase, AgentSummaryResponseDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.AgentId))
            .ForMember(d => d.FirstName, o => o.MapFrom(s => s.Agent.AgentFirstName))
            .ForMember(d => d.LastName, o => o.MapFrom(s => s.Agent.AgentLastName))
            .ForMember(d => d.CompanyName, o => o.MapFrom(s => s.Agent.CompanyName));

        CreateMap<ListingCase, ListingCaseDetailsResponseDto>()
            .ForMember(d => d.Agents, o => o.MapFrom(s => s.AgentListingCases));

        CreateMap<UpdateListingCaseRequestDto, ListingCase>();

        CreateMap<CreateCaseContactRequestDto, CaseContact>();
        CreateMap<CaseContact, CaseContactResponseDto>();
    }
}
