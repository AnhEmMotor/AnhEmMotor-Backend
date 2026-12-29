using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Đơn vị được quản lý theo một phân công tài khoản–đơn vị.</summary>
    public class MRes_AccountBusinessUnitManagement
    {
        public int Id { get; set; }
        public int AccountBusinessUnitId { get; set; }
        public int BusinessUnitId { get; set; }
        public Res_CustomIdName BusinessUnitObj { get; set; }
    }
}
