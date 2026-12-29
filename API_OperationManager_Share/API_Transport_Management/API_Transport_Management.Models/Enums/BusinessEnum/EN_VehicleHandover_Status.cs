namespace API_Transport_Management.Models.Enums.BusinessEnum
{
    /// <summary>Trạng thái bàn giao xe giữa các đơn vị trong cùng Supplier.</summary>
    public enum EN_VehicleHandover_Status : short
    {
        /// <summary>Chờ nhận; xe tạm ngừng nhận phân công và cập nhật.</summary>
        Pending = 0,

        /// <summary>Hoàn tất, đã đổi đơn vị quản lý và tài xế mặc định của xe.</summary>
        Completed = 1,

        /// <summary>Đã hủy khi còn chờ nhận; giữ nguyên đơn vị và tài xế của xe.</summary>
        Cancelled = 2
    }
}

