using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace Auto_shop_api.Models
{
    [Table("car_full_details")]
    public class CarFullDetail
    {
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

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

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

        // JSON поля из представления
        [Column("features")]
        public string Features { get; set; } = "[]";

        [Column("photos")]
        public string Photos { get; set; } = "[]";

        [Column("seller_info")]
        public string SellerInfo { get; set; } = "{}";

        [Column("advertisement_info")]
        public string AdvertisementInfo { get; set; } = "{}";

        // Вычисляемые свойства для удобства
        [NotMapped]
        public JsonElement FeaturesJson => JsonSerializer.Deserialize<JsonElement>(Features);

        [NotMapped]
        public JsonElement PhotosJson => JsonSerializer.Deserialize<JsonElement>(Photos);

        [NotMapped]
        public JsonElement SellerInfoJson => JsonSerializer.Deserialize<JsonElement>(SellerInfo);

        [NotMapped]
        public JsonElement AdvertisementInfoJson => JsonSerializer.Deserialize<JsonElement>(AdvertisementInfo);
    }
}