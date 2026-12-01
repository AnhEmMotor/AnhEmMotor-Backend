namespace Application.Models.Request;

public class MReq_Brand
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? NameJson { get; set; }
    public string? Origin { get; set; }
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
    public string? DescriptionJson { get; set; }
}

public class MReq_Brand_FullParam
{
    public int? Id { get; set; }
    public string? SearchText { get; set; }
    public string? Name { get; set; }
    public string? Origin { get; set; }
}
