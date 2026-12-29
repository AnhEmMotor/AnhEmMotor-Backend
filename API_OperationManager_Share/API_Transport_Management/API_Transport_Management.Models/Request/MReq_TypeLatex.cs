namespace API_Transport_Management.Models.Request
{
    /// <summary>Danh mục loại mủ theo Supplier; Id dùng khi cập nhật, không chuyển danh mục sang Supplier khác.</summary>
    public class MReq_TypeLatex
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string Name { get; set; }
        /// <summary>Trạng thái khi cập nhật loại mủ.</summary>
        public short Status { get; set; } = 1;
    }

    /// <summary>Lọc danh mục trong Supplier được phép; không phân trang.</summary>
    public class MReq_TypeLatex_FullParam
    {
        /// <summary>Chuỗi trạng thái cách nhau bằng dấu phẩy, ví dụ 0,1; luôn loại bản ghi xóa mềm.</summary>
        public string SequenceStatus { get; set; }
        public int? Id { get; set; }
        public int SupplierId { get; set; }
        public string SearchText { get; set; }
    }
}
