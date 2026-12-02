using Application.Models.Common;

namespace Application.Models.Response;

public class MRes_ConversionTool : BaseModel.History
{
    public int Id { get; set; }
    public string Type { get; set; } = "Popup";
    public string Name { get; set; } = string.Empty;
    public string? Content { get; set; }
    public int? DelaySeconds { get; set; }
    public string? Pages { get; set; }
    public bool IsActive { get; set; }
    public int Views { get; set; }
    public int Clicks { get; set; }
    public string? ImageUrl { get; set; }
    public string? Url { get; set; }
    public string? Status { get; set; }
    public int Leads { get; set; }
}
