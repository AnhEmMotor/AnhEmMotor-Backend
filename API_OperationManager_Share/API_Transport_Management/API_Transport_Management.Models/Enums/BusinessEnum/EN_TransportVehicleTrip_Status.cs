namespace API_Transport_Management.Models.Enums.BusinessEnum
{
    /// <summary>Trạng thái phân công xe vào Trip; khác với trạng thái chạy thực tế.</summary>
    public enum EN_TransportVehicleTrip_Status : short
    {
        /// <summary>Phân công đã hủy.</summary>
        Cancelled = 0,

        /// <summary>Phân công còn hiệu lực.</summary>
        Active = 1
    }
}

