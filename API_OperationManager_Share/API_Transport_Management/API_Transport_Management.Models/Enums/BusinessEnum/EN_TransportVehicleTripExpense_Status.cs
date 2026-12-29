namespace API_Transport_Management.Models.Enums.BusinessEnum
{
    /// <summary>Trạng thái phiếu chi phí; chỉ được duyệt hoặc hủy một lần khi đang chờ duyệt.</summary>
    public enum EN_TransportVehicleTripExpense_Status : short
    {
        /// <summary>Chờ điều vận duyệt hoặc hủy.</summary>
        PendingApproval = 0,

        /// <summary>Đã duyệt, khóa thay đổi.</summary>
        Approved = 1,

        /// <summary>Đã hủy, khóa thay đổi.</summary>
        Cancelled = 2
    }
}

