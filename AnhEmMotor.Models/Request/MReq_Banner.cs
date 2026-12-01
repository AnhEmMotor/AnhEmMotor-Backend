namespace Application.Models.Request;

public class MReq_Banner
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? DesktopImageUrl { get; set; }
    public string? MobileImageUrl { get; set; }
    public string? Description { get; set; }
    public string? CtaLink { get; set; }
    public string? CtaLabel { get; set; }
    public string? Placement { get; set; }
}

public class MReq_Banner_FullParam
{
    public int? Id { get; set; }
    public string? Placement { get; set; }
    public string? SearchText { get; set; }
}
