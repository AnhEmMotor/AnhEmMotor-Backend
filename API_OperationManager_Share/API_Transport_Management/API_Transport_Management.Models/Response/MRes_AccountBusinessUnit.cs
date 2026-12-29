namespace API_Transport_Management.Models.Response
{
    /// <summary>Phân công đơn vị của tài khoản, gồm khoảng hiệu lực và thông tin đơn vị.</summary>
    public class MRes_AccountBusinessUnit
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public int BusinessUnitId { get; set; }
        public DateOnly EffectiveFrom { get; set; }
        public DateOnly? EffectiveTo { get; set; }
        public MRes_BusinessUnit BusinessUnitObj { get; set; }
        public List<MRes_AccountBusinessUnitManagement> AccountBusinessUnitManagementObjs { get; set; } = [];
    }
}
