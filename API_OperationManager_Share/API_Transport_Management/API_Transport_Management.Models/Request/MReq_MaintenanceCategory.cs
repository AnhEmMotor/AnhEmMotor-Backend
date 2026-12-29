using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Hạng mục bảo dưỡng theo Supplier; audit lấy từ JWT và thời gian server.</summary>
    public class MReq_MaintenanceCategory : BaseModel.History
    {
        public MReq_MaintenanceCategory() => Status = 1;

        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string Name { get; set; }
        public string Remark { get; set; }
    }

    /// <summary>Lọc hạng mục trong Supplier được phép; trả toàn bộ bản ghi chưa xóa sau lọc.</summary>
    public class MReq_MaintenanceCategory_FullParam
    {
        public string SequenceStatus { get; set; }
        public int? Id { get; set; }
        public int SupplierId { get; set; }
        public string SearchText { get; set; }
    }
}
