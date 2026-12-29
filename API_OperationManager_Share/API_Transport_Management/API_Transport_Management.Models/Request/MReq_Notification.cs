namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu Notification.</summary>
    public class MReq_Notification
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string ActionUrl { get; set; }
    }

    /// <summary>Dữ liệu Notification.</summary>
    public class MReq_Notification_GroupPermit : MReq_Notification
    {
        public int GroupPermitId { get; set; }
    }

    /// <summary>Dữ liệu Notification.</summary>
    public class MReq_Notification_ListGroupPermit : MReq_Notification
    {
        public string JsonDataGroupPermit { get; set; }
    }

    /// <summary>Dữ liệu Notification.</summary>
    public class MReq_Notification_AccountId : MReq_Notification
    {
        public int AccountId { get; set; }
    }

    /// <summary>Dữ liệu Notification.</summary>
    public class MReq_Notification_ListAccountId : MReq_Notification
    {
        public string JsonDataAccount { get; set; }
    }
}
