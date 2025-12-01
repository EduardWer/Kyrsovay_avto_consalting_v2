namespace Auto_shop_site.Models;

using System.Text.Json.Serialization;

public class Car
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

    [JsonPropertyName("features")]
    public string Features { get; set; } = string.Empty;

    [JsonPropertyName("photos")]
    public string Photos { get; set; } = string.Empty;

    [JsonPropertyName("sellerInfo")]
    public string SellerInfo { get; set; } = string.Empty;

    [JsonPropertyName("advertisementInfo")]
    public string AdvertisementInfo { get; set; } = string.Empty;

    [JsonPropertyName("featuresJson")]
    public List<Feature> FeaturesJson { get; set; } = new();

    [JsonPropertyName("photosJson")]
    public List<Photo> PhotosJson { get; set; } = new();

    [JsonPropertyName("sellerInfoJson")]
    public SellerInfo? SellerInfoJson { get; set; }

    [JsonPropertyName("advertisementInfoJson")]
    public AdvertisementInfo? AdvertisementInfoJson { get; set; }
}

public class Feature
{
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;

    [JsonPropertyName("feature_id")]
    public int FeatureId { get; set; }

    [JsonPropertyName("feature_name")]
    public string FeatureName { get; set; } = string.Empty;

    [JsonPropertyName("feature_type")]
    public string FeatureType { get; set; } = string.Empty;
}

public class Photo
{
    [JsonPropertyName("is_main")]
    public bool IsMain { get; set; }

    [JsonPropertyName("photo_id")]
    public int PhotoId { get; set; }

    [JsonPropertyName("photo_url")]
    public string PhotoUrl { get; set; } = string.Empty;

    [JsonPropertyName("sort_order")]
    public int SortOrder { get; set; }
}

public class SellerInfo
{
    [JsonPropertyName("city")]
    public string City { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonPropertyName("user_id")]
    public int UserId { get; set; }

    [JsonPropertyName("full_name")]
    public string FullName { get; set; } = string.Empty;

    [JsonPropertyName("user_type")]
    public string UserType { get; set; } = string.Empty;

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("dealer_name")]
    public string? DealerName { get; set; }
}

public class AdvertisementInfo
{
    [JsonPropertyName("ad_id")]
    public int AdId { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("is_active")]
    public bool IsActive { get; set; }

    [JsonPropertyName("views_count")]
    public int ViewsCount { get; set; }

    [JsonPropertyName("published_at")]
    public DateTime PublishedAt { get; set; }
}