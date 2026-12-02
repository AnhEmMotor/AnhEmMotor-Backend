namespace Application.Models.Request;

public class MReq_ConversionTool
{
    public int Id { get; set; }
    public string Type { get; set; } = "Popup";
    public string Name { get; set; } = string.Empty;
    public string? Content { get; set; }
    public int? DelaySeconds { get; set; }
    public string? Pages { get; set; }
    public bool IsActive { get; set; } = true;
    public string? ImageUrl { get; set; }
    public string? Url { get; set; }
    public string? Status { get; set; }
}

public class MReq_ConversionTool_FullParam
{
    public int? Id { get; set; }
    public string? Type { get; set; }
    public bool? IsActive { get; set; }
    public string? Status { get; set; }
    public string? SearchText { get; set; }
}
