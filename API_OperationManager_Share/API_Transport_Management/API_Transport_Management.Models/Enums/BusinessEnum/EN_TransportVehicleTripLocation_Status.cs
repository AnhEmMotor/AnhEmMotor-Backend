namespace API_Transport_Management.Models.Enums.BusinessEnum
{
    /// <summary>Trạng thái xe đi qua địa điểm trong chuyến.</summary>
    public enum EN_TransportVehicleTripLocation_Status : short
    {
        /// <summary>Xe chưa đến địa điểm.</summary>
        NotArrived = 0,

        /// <summary>Xe đã đến, đã đi qua địa điểm.</summary>
        Arrived = 1
    }
}

