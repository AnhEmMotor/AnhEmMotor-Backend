using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu quản lý danh mục và nhóm quyền.</summary>
    public class MRes_GroupPermit : BaseModel.History
    {
        public int Id { get; set; }

        public int? SupplierId { get; set; }

        public string Code { get; set; }

        public string Email { get; set; }

        public byte Type { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public short IsDefault { get; set; }
    }

}
