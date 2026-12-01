namespace Application.Models.Common;

public static class BaseModel
{
    public class History
    {
        public DateTimeOffset? CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
    }
}

public class Res_CustomIdName
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
