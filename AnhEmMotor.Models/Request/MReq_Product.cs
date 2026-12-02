namespace Application.Models.Request;

public class MReq_Product
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? NameJson { get; set; }
    public string? ShortDescription { get; set; }
    public string? ShortDescriptionJson { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaTitleJson { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaDescriptionJson { get; set; }
    public int? CategoryId { get; set; }
    public string? StatusId { get; set; }
    public int? BrandId { get; set; }
    public string? Origin { get; set; }
    public string? WarrantyPeriod { get; set; }
    public string? Unit { get; set; }
}

public class MReq_Product_FullParam
{
    public int? Id { get; set; }
    public int? CategoryId { get; set; }
    public int? BrandId { get; set; }
    public string? StatusId { get; set; }
    public string? SearchText { get; set; }
}
