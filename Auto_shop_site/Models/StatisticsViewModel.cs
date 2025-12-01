namespace Auto_shop_site.Models;

public class StatisticsViewModel
{
    public int TotalPurchases { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AveragePurchasePrice { get; set; }
    public int TotalUsers { get; set; }
    public int TotalCars { get; set; }
    public List<PurchaseViewModel> RecentPurchases { get; set; } = new List<PurchaseViewModel>();
    public List<BrandStatistic> BrandStatistics { get; set; } = new List<BrandStatistic>();
    public List<MonthlyStatistic> MonthlyStatistics { get; set; } = new List<MonthlyStatistic>();
    public List<UserTypeStatistic> UserTypeStatistics { get; set; } = new List<UserTypeStatistic>();
}