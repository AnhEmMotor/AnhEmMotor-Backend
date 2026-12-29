namespace API_Transport_Management.Models.Enums
{
    /// <summary>Trạng thái kết nối ứng dụng theo luồng webhook hiện có.</summary>
    public enum EN_LinkedAppConnect_Status : short
    {
        /// <summary>Đã chặn kết nối.</summary>
        Blocked = -2,

        /// <summary>Đã xóa mềm.</summary>
        Deleted = -1,

        /// <summary>Đang chờ chấp nhận.</summary>
        Pending = 0,

        /// <summary>Đã chấp nhận kết nối.</summary>
        Connected = 1,

        /// <summary>Đã từ chối kết nối.</summary>
        Rejected = 2
    }
}

