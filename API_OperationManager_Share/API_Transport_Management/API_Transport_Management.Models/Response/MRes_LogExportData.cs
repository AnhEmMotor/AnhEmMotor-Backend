namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu LogExportData.</summary>
    public class MRes_LogExportData
    {
        public long Id { get; set; }

        public int Type { get; set; }

        public string Remark { get; set; }

        public DateTime CreatedAt { get; set; }

        public int CreatedBy { get; set; }

        public MRes_Account CreatedObj { get; set; }
    }
}
