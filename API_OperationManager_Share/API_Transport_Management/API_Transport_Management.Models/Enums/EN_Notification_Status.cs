namespace API_Transport_Management.Models.Enums
{
    /// <summary>Trạng thái đọc thông báo.</summary>
    public enum EN_Notification_Status : short
    {
        /// <summary>Đã xóa mềm.</summary>
        Deleted = -1,

        /// <summary>Chưa đọc.</summary>
        Unread = 1,

        /// <summary>Đã đọc.</summary>
        Read = 2
    }
}

