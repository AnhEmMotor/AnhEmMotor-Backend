namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu ManagedAccount.</summary>
    public class MRes_ManagedAccount
    {
        public int Id { get; set; }

        public int ManagerAccountId { get; set; }

        public int AccountId { get; set; }

        public int Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public int CreatedBy { get; set; }

        public MRes_Account ManagerAccountObj { get; set; }

        public MRes_Account AccountObj { get; set; }
    }
}
