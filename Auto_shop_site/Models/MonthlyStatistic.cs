namespace Auto_shop_site.Models;

public class MonthlyStatistic
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int SalesCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
}