namespace API_Transport_Management.Models.Enums.BusinessEnum
{
    /// <summary>Trạng thái xử lý báo cáo sự cố.</summary>
    public enum EN_TransportIncidentReport_Status : short
    {
        /// <summary>Báo cáo mới do tài xế tạo.</summary>
        Created = 0,

        /// <summary>Điều vận đã cập nhật xử lý sự cố.</summary>
        Resolved = 1
    }
}

