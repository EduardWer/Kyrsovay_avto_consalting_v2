namespace Auto_shop_site.Models;

public class FavoriteViewModel
{
    public int CarId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public int ViewsCount { get; set; }
    public DateTime PublishedAt { get; set; }
    public DateTime AddedAt { get; set; }
    public int AdId { get; set; }
}