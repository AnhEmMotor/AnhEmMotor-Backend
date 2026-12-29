namespace API_Transport_Management.Models.Enums.BusinessEnum
{
    /// <summary>Trạng thái chuyến điều vận.</summary>
    public enum EN_Trip_Status : short
    {
        /// <summary>Mới tạo: ghép yêu cầu, xe và sắp xếp địa điểm thành lộ trình.</summary>
        Created = 0,

        /// <summary>Đang di chuyển khi tài xế xác nhận bắt đầu chuyến xe.</summary>
        InTransit = 1,

        /// <summary>Hoàn thành khi tất cả xe đã đi qua hết địa điểm của Trip.</summary>
        Completed = 2,

        /// <summary>Điều vận hủy khi xe chưa di chuyển.</summary>
        Cancelled = 3,

        /// <summary>Có xe trong Trip gặp sự cố.</summary>
        Incident = 4
    }
}

