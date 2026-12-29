namespace API_Transport_Management.Models.Enums
{
    /// <summary>Các mã loại tài khoản dùng trong API và dữ liệu lưu trữ.</summary>
    public static class EN_Account_Type
    {
        /// <summary>Tài khoản quản trị, được chuyển Supplier làm việc.</summary>
        public const string ADM = "ADM";

        /// <summary>Tài khoản thông thường, chỉ làm việc trong Supplier của mình.</summary>
        public const string CUS = "CUS";
    }
}
