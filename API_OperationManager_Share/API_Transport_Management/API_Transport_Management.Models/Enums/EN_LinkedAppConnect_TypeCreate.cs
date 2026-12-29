namespace API_Transport_Management.Models.Enums
{
    /// <summary>Nguồn khởi tạo liên kết ứng dụng.</summary>
    public enum EN_LinkedAppConnect_TypeCreate : short
    {
        /// <summary>Liên kết được tạo từ hệ thống hiện tại.</summary>
        InternalCreate = 0,

        /// <summary>Yêu cầu liên kết từ ứng dụng bên ngoài.</summary>
        ExternalRequest = 1
    }
}

