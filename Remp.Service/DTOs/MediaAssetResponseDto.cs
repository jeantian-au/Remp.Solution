using Remp.Models.Enums;

namespace Remp.Service.DTOs;

public class MediaAssetResponseDto
{
    public int Id { get; set; }
    public MediaType MediaType { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public DateTime UploadAt { get; set; }
    public bool IsSelect { get; set; }
    public bool IsHero { get; set; }
}
