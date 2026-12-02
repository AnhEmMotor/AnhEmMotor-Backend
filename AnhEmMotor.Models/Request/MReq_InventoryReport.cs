namespace Application.Models.Request;

public class MReq_InventoryReport_Summary
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public int? Month { get; set; }
    public int? Year { get; set; }
}

public class MReq_InventoryReport_Export
{
    public string? SearchTerm { get; set; }
    public int? Month { get; set; }
    public int? Year { get; set; }
}
