namespace API_Transport_Management.Models.Response
{
    /// <summary>Thông tin tài khoản kèm lịch bận, chỉ dùng tại GetListFullParamAndResponse.</summary>
    public class MRes_Account_FullParamAndResponse : MRes_Account
    {
        /// <summary>Rảnh theo khoảng thời gian; không truyền hai mốc quy ước true, chưa kiểm tra lịch.</summary>
        public bool IsAvailable { get; set; } = true;
        /// <summary>Các chuyến khiến tài xế không thể nhận lịch mới.</summary>
        public List<MRes_Account_Trip> TripObjs { get; set; } = [];
    }

    /// <summary>Thông tin rút gọn của chuyến khiến tài xế bận.</summary>
    public class MRes_Account_Trip
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public short Status { get; set; }
    }
}
