namespace API_Transport_Management.Models.Response
{
    /// <summary>Loại mủ sau cân theo Supplier; 1 hoạt động, 0 tạm khóa, -1 xóa mềm.</summary>
    public class MRes_TypeLatex
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string Name { get; set; }
        public short Status { get; set; }
        public int? ExternalId { get; set; }
        public string ExternalType { get; set; }
    }
}
