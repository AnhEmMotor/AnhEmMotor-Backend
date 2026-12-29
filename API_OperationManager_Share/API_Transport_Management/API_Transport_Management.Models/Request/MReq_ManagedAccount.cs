namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu ManagedAccount.</summary>
    public class MReq_ManagedAccount
    {
        public int Id { get; set; }

        public int ManagerAccountId { get; set; }

        public int AccountId { get; set; }

        public short Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public int CreatedBy { get; set; }
    }
}
