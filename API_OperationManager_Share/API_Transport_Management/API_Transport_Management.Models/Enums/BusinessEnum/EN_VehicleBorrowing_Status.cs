namespace API_Transport_Management.Models.Enums.BusinessEnum
{
    /// <summary>Vòng đời phiếu mượn xe; chỉ phiếu đã duyệt và chưa trả được dùng phân công.</summary>
    public enum EN_VehicleBorrowing_Status : short
    {
        PendingApproval = 0,
        Approved = 1,
        Returned = 2,
        Cancelled = 3
    }
}

