using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Các trường chung khi tạo Trip thường hoặc trực tiếp, nhận từ query.</summary>
    public abstract class MReq_Trip_CreateBase : BaseModel.History
    {
        /// <summary>Mảng JSON các cặp TransportVehicleId và DriverId.</summary>
        public string TransportVehicleTrips { get; set; }
        /// <summary>Mảng JSON các lượt TransportLocationId và Sort; được lặp địa điểm.</summary>
        public string TransportTripLocations { get; set; }
        public int SupplierId { get; set; }
        public int BusinessUnitId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        /// <summary>Mã bắt buộc khi tạo nội bộ; bật đồng bộ thì lấy mã do hệ thống nhận trả về.</summary>
        public string Code { get; set; }
        public float Distance { get; set; }
    }

    /// <summary>Tạo chuyến từ Request có sẵn, kèm phân công xe/tài xế và lộ trình.</summary>
    public class MReq_Trip : MReq_Trip_CreateBase
    {
        /// <summary>Mảng JSON ID Request, ví dụ [1,2].</summary>
        public string TransportRequestIds { get; set; }
    }

    /// <summary>Tạo Trip và một Request ngầm trong cùng transaction; nguồn tạo do Backend quyết định.</summary>
    public class MReq_Trip_CreateDirect : MReq_Trip_CreateBase
    {
        /// <summary>Khối lượng mủ nước dự tính (kg), lưu vào Request ngầm; được để null.</summary>
        public decimal? WeightWater { get; set; }
        /// <summary>Khối lượng mủ tạp dự tính (kg), lưu vào Request ngầm; độc lập với mủ nước.</summary>
        public decimal? WeightImpurity { get; set; }
        /// <summary>1: Chở mủ; 2: Công tác; 3: Khác. Dùng chung cho Trip và Request ngầm.</summary>
        public int Type { get; set; }
        /// <summary>Ghi chú của Request ngầm.</summary>
        public string Remark { get; set; }
    }

    /// <summary>Thay toàn bộ phân công xe/tài xế, sửa lịch và thứ tự các lượt điểm khi Trip còn mới tạo.</summary>
    public class MReq_Trip_Update : BaseModel.History
    {
        /// <summary>Mảng JSON đầy đủ các cặp xe/tài xế được chọn sau cập nhật.</summary>
        public string TransportVehicleTrips { get; set; }
        /// <summary>Mảng JSON đầy đủ ID lượt điểm đã có và Sort mới; không thêm/xóa/đổi địa điểm.</summary>
        public string TransportTripLocations { get; set; }
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    /// <summary>Lấy mọi Trip phù hợp bộ lọc; lịch Trip giao với khoảng ngày chọn, không phân trang.</summary>
    public class MReq_Trip_FullParam
    {
        /// <summary>Trạng thái cách nhau bằng dấu phẩy, ví dụ 0,3; bỏ trống lấy mọi trạng thái chưa xóa mềm.</summary>
        public string SequenceStatus { get; set; }
        public int? Id { get; set; }
        public int SupplierId { get; set; }
        /// <summary>ID tài xế thực tế trong phân công còn hiệu lực; bỏ trống hoặc 0 thì không lọc.</summary>
        public int? DriverId { get; set; }
        /// <summary>Mảng JSON ID đơn vị điều chuyến, ví dụ [1,2]; không truyền hoặc [] trả danh sách rỗng.</summary>
        public string BusinessUnitIds { get; set; }
        /// <summary>Lịch Trip phải kết thúc sau đầu ngày được chọn.</summary>
        public DateOnly? FromDate { get; set; }
        /// <summary>Lịch Trip phải bắt đầu trước đầu ngày kế tiếp, bao gồm hết ngày được chọn.</summary>
        public DateOnly? ToDate { get; set; }
        public int? Type { get; set; }
        public string Code { get; set; }
        public string SearchText { get; set; }
    }

    /// <summary>Hủy toàn Trip đang sự cố; bắt buộc lý do, ADM hoặc CUS quản lý đơn vị điều phối.</summary>
    public class MReq_Trip_CancelByIncident
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string ResolutionRemark { get; set; }
    }

    /// <summary>Một xe và tài xế thực tế được phân công vào chuyến.</summary>
    public class MReq_Trip_Vehicle
    {
        public int TransportVehicleId { get; set; }
        public int DriverId { get; set; }
        /// <summary>Phiếu đã duyệt dùng để phân công xe mượn; null/0 là xe nhà.</summary>
        public int? VehicleBorrowingId { get; set; }
    }

    /// <summary>Một lượt địa điểm trong lộ trình mới; Sort duy nhất trong Trip.</summary>
    public class MReq_Trip_Location
    {
        public int TransportLocationId { get; set; }
        public int Sort { get; set; }
    }

    /// <summary>Thứ tự mới của một lượt điểm đã có; Id là TransportTripLocation.Id.</summary>
    public class MReq_Trip_LocationSort
    {
        public int Id { get; set; }
        public int Sort { get; set; }
    }
}
