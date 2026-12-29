namespace API_Transport_Management.Models.Enums.BusinessEnum
{
    /// <summary>Trạng thái xử lý yêu cầu điều vận.</summary>
    public enum EN_TransportRequest_Status : short
    {
        /// <summary>Chờ điều phối.</summary>
        PendingDispatch = 0,

        /// <summary>Đã điều phối.</summary>
        Dispatched = 1,

        /// <summary>Đang thực hiện khi tài xế xác nhận bắt đầu chuyến xe.</summary>
        InProgress = 2,

        /// <summary>Hoàn thành khi tất cả xe đã đi qua hết địa điểm của yêu cầu.</summary>
        Completed = 3,

        /// <summary>Đã hủy; đội được hủy khi yêu cầu đang chờ điều phối.</summary>
        Cancelled = 4
    }
}

