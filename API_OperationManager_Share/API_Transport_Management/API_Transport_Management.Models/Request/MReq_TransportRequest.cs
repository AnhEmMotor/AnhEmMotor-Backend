using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Yêu cầu điều vận nhận từ query; trạng thái và lịch sử do Backend quản lý.</summary>
    public class MReq_TransportRequest : BaseModel.History
    {
        /// <summary>Ít nhất một điểm; chuỗi mảng ID dạng JSON theo VietLao, ví dụ: [1,2,3].</summary>
        public string TransportLocationIds { get; set; }
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int BusinessUnitId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        /// <summary>1: Chở mủ; 2: Công tác; 3: Khác. Không được đổi sau khi tạo.</summary>
        public int Type { get; set; }
        public string Remark { get; set; }

        /// <summary>Khối lượng mủ nước dự tính (kg); null khi chưa khai báo/không áp dụng.</summary>
        public decimal? WeightWater { get; set; }
        /// <summary>Khối lượng mủ tạp dự tính (kg), độc lập với mủ nước.</summary>
        public decimal? WeightImpurity { get; set; }
    }

    /// <summary>Lấy toàn bộ Request phù hợp bộ lọc trong Supplier được phép; không phân trang.</summary>
    public class MReq_TransportRequest_FullParam
    {
        /// <summary>Chuỗi trạng thái cách nhau bằng dấu phẩy, ví dụ: 0,1; bỏ trống để lấy mọi trạng thái chưa xóa mềm.</summary>
        public string SequenceStatus { get; set; }
        public int? Id { get; set; }
        public int SupplierId { get; set; }
        /// <summary>Chuỗi JSON danh sách ID đơn vị, ví dụ: [1,2,3]; bỏ trống hoặc [] trả danh sách rỗng.</summary>
        public string BusinessUnitIds { get; set; }
        public int? TransportLocationId { get; set; }

        /// <summary>Lọc ngày tạo từ đầu ngày được chọn.</summary>
        public DateOnly? FromDate { get; set; }

        /// <summary>Lọc ngày tạo đến hết ngày được chọn.</summary>
        public DateOnly? ToDate { get; set; }
        public int? Type { get; set; }
        public string SearchText { get; set; }
    }
}
