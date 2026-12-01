using Application.Models.Common;

namespace Application.Models.Response;

public class MRes_Banner : BaseModel.History
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string DesktopImageUrl { get; set; } = string.Empty;
    public string? MobileImageUrl { get; set; }
    public string? Description { get; set; }
    public string? CtaLink { get; set; }
    public string? CtaLabel { get; set; }
    public string? Placement { get; set; }
}
