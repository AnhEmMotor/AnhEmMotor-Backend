namespace Domain.Enums;

public enum EN_User_Status : short
{
    Deleted = -1,
    Banned = 0,
    Active = 1
}

public static class EN_User_StatusExtensions
{
    public static string? ToDbStatus(short status) => status switch
    {
        (short)EN_User_Status.Banned => "Banned",
        (short)EN_User_Status.Active => "Active",
        _ => null
    };
}
