using Application.Models.Common;

namespace Application.Models.Response;

public class MRes_Brand : BaseModel.History
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? NameJson { get; set; }
    public string? Origin { get; set; }
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
    public string? DescriptionJson { get; set; }
}
