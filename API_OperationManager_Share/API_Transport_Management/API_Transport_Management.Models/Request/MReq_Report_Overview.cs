namespace API_Transport_Management.Models.Request
{
    /// <summary>Bộ lọc trang tổng quan; khoảng ngày chỉ áp dụng cho chuyến và chi phí trong kỳ.</summary>
    public class MReq_Report_Overview
    {
        public int SupplierId { get; set; }
        /// <summary>Mảng JSON ID đơn vị; bỏ trống lấy toàn Supplier, [] hoặc JSON null trả số liệu rỗng.</summary>
        public string BusinessUnitIds { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        /// <summary>False: gom biểu đồ theo ngày; true: gom theo tháng.</summary>
        public bool GroupByMonth { get; set; }
    }
}
