namespace API_Transport_Management.Models.Enums.BusinessEnum
{
    /// <summary>Trạng thái phân công yêu cầu vào Trip; giữ lịch sử khi hủy.</summary>
    public enum EN_TransportRequestTrip_Status : short
    {
        /// <summary>Phân công đã hủy.</summary>
        Cancelled = 0,

        /// <summary>Phân công còn hiệu lực.</summary>
        Active = 1
    }
}

