namespace Auto_shop_site.Models;

// Models/Brand.cs
public class Brand
{
    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Class { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MinPrice { get; set; }
    public int CarCount { get; set; }
    public string LogoUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}