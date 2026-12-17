namespace NPO_Workflow.Helpers;

public static class RoleNameHelper
{
    public static string GetDisplayName(string roleName)
    {
        return roleName switch
        {
            "admin" => "Админ",
            "director" => "Директор",
            "technologist" => "Технолог",
            "normirovshchik" => "Нормировщик",
            _ => roleName
        };
    }
}