

using System.Text.Json.Serialization;

namespace Auto_shop_site.Models
{
    public class CarFullDetails
    {
        [JsonPropertyName("carId")]
        public int CarId { get; set; }

        [JsonPropertyName("vin")]
        public string Vin { get; set; } = string.Empty;

        [JsonPropertyName("manufactureYear")]
        public int ManufactureYear { get; set; }

        [JsonPropertyName("mileage")]
        public int Mileage { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; } = string.Empty;

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("engineVolume")]
        public double EngineVolume { get; set; }

        [JsonPropertyName("powerHp")]
        public int PowerHp { get; set; }

        [JsonPropertyName("transmission")]
        public string Transmission { get; set; } = string.Empty;

        [JsonPropertyName("driveType")]
        public string DriveType { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("isSold")]
        public bool IsSold { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("modelId")]
        public int ModelId { get; set; }

        [JsonPropertyName("modelName")]
        public string ModelName { get; set; } = string.Empty;

        [JsonPropertyName("vehicleType")]
        public string VehicleType { get; set; } = string.Empty;

        [JsonPropertyName("brandId")]
        public int BrandId { get; set; }

        [JsonPropertyName("brandName")]
        public string BrandName { get; set; } = string.Empty;

        [JsonPropertyName("generationId")]
        public int GenerationId { get; set; }

        [JsonPropertyName("generationName")]
        public string GenerationName { get; set; } = string.Empty;

        [JsonPropertyName("productionStart")]
        public int ProductionStart { get; set; }

        [JsonPropertyName("productionEnd")]
        public int? ProductionEnd { get; set; }

        [JsonPropertyName("featuresJson")]
        public List<Feature> FeaturesJson { get; set; } = new();

        [JsonPropertyName("photosJson")]
        public List<Photo> PhotosJson { get; set; } = new();

        [JsonPropertyName("sellerInfoJson")]
        public SellerInfo? SellerInfoJson { get; set; }

        [JsonPropertyName("advertisementInfoJson")]
        public AdvertisementInfo? AdvertisementInfoJson { get; set; }
    }

    
    
   

}