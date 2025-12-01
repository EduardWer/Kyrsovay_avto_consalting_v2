namespace Auto_shop_site.Models;

public class UserTypeStatistic
{
    public string UserType { get; set; }
    public int Count { get; set; }
    public string DisplayName => UserType switch
    {
        "private" => "Частные",
        "dealer" => "Дилеры",
        "admin" => "Администраторы",
        _ => UserType
    };
}