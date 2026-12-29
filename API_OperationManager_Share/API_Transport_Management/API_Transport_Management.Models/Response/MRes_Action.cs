namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu quản lý danh mục và nhóm quyền.</summary>
    public class MRes_Action
    {
        public int Id { get; set; }

        public int ControllerId { get; set; }

        public string Keycode { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int? Status { get; set; }

        public int? Sort { get; set; }

    }
}
