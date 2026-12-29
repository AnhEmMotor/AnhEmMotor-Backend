namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu LogSessionAccount.</summary>
    public class MRes_LogSessionAccount
    {
        public long Id { get; set; }

        public int AccountId { get; set; }

        public DateTime CreatedAt { get; set; }

        public MRes_Account AccountObj { get; set; }
    }
}
