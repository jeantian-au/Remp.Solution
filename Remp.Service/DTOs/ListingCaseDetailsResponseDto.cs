
namespace Remp.Service.DTOs;

public class ListingCaseDetailsResponseDto : ListingCaseResponseDto
{
    public List<MediaAssetResponseDto> MediaAssets { get; set; } = new();
    public List<AgentSummaryResponseDto> Agents { get; set; } = new();
}
