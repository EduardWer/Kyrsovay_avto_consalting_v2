using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_shop_api.Models
{
    [Table("advertisement_details")]
    public class AdvertisementDetail
    {
        [Column("ad_id")] // Явно указываем имя столбца
        public int AdId { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("is_active")]
        public bool IsActive { get; set; }

        [Column("published_at")]
        public DateTime PublishedAt { get; set; }

        [Column("views_count")]
        public int ViewsCount { get; set; }

        [Column("car_id")]
        public int CarId { get; set; }

        [Column("vin")]
        public string Vin { get; set; } = string.Empty;

        [Column("manufacture_year")]
        public int ManufactureYear { get; set; }

        [Column("mileage")]
        public int Mileage { get; set; }

        [Column("color")]
        public string Color { get; set; } = string.Empty;

        [Column("price")]
        public decimal Price { get; set; }

        [Column("engine_volume")]
        public decimal EngineVolume { get; set; }

        [Column("power_hp")]
        public int PowerHp { get; set; }

        [Column("transmission")]
        public string Transmission { get; set; } = string.Empty;

        [Column("drive_type")]
        public string DriveType { get; set; } = string.Empty;

        [Column("description")]
        public string? Description { get; set; }

        [Column("is_sold")]
        public bool IsSold { get; set; }

        [Column("car_created_at")]
        public DateTime CarCreatedAt { get; set; }

        [Column("model_id")]
        public int ModelId { get; set; }

        [Column("model_name")]
        public string ModelName { get; set; } = string.Empty;

        [Column("vehicle_type")]
        public string VehicleType { get; set; } = string.Empty;

        [Column("brand_id")]
        public int BrandId { get; set; }

        [Column("brand_name")]
        public string BrandName { get; set; } = string.Empty;

        [Column("generation_id")]
        public int? GenerationId { get; set; }

        [Column("generation_name")]
        public string? GenerationName { get; set; }

        [Column("production_start")]
        public int? ProductionStart { get; set; }

        [Column("production_end")]
        public int? ProductionEnd { get; set; }

        [Column("seller_id")]
        public int SellerId { get; set; }

        [Column("seller_name")]
        public string SellerName { get; set; } = string.Empty;

        [Column("seller_email")]
        public string SellerEmail { get; set; } = string.Empty;

        [Column("seller_phone")]
        public string SellerPhone { get; set; } = string.Empty;

        [Column("user_type")]
        public string UserType { get; set; } = string.Empty;

        [Column("dealer_name")]
        public string? DealerName { get; set; }

        [Column("seller_city")]
        public string SellerCity { get; set; } = string.Empty;

        [Column("main_photo_url")]
        public string? MainPhotoUrl { get; set; }

        [Column("photos_count")]
        public int PhotosCount { get; set; }

        [Column("favorites_count")]
        public int FavoritesCount { get; set; }
    }
}