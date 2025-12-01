namespace Auto_shop_site.Models;

using System.Text.Json;
using System.Text.Json.Serialization;

public class ApiCar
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

    // Принимаем как object чтобы избежать ошибок
    [JsonPropertyName("features")]
    public JsonElement? Features { get; set; }

    [JsonPropertyName("photos")]
    public JsonElement? Photos { get; set; }

    [JsonPropertyName("sellerInfo")]
    public JsonElement? SellerInfo { get; set; }

    [JsonPropertyName("advertisementInfo")]
    public JsonElement? AdvertisementInfo { get; set; }

    // Преобразуем в Car
    public Car ToCar()
    {
        var car = new Car
        {
            CarId = this.CarId,
            Vin = this.Vin,
            ManufactureYear = this.ManufactureYear,
            Mileage = this.Mileage,
            Color = this.Color,
            Price = this.Price,
            EngineVolume = this.EngineVolume,
            PowerHp = this.PowerHp,
            Transmission = this.Transmission,
            DriveType = this.DriveType,
            Description = this.Description,
            IsSold = this.IsSold,
            CreatedAt = this.CreatedAt,
            ModelId = this.ModelId,
            ModelName = this.ModelName,
            VehicleType = this.VehicleType,
            BrandId = this.BrandId,
            BrandName = this.BrandName,
            GenerationId = this.GenerationId,
            GenerationName = this.GenerationName,
            ProductionStart = this.ProductionStart,
            ProductionEnd = this.ProductionEnd,
            Features = "",
            Photos = "",
            SellerInfo = "",
            AdvertisementInfo = ""
        };

        // Парсим фото если они есть
        if (Photos.HasValue && Photos.Value.ValueKind == JsonValueKind.Array)
        {
            try
            {
                car.PhotosJson = JsonSerializer.Deserialize<List<Photo>>(Photos.Value.GetRawText()) ?? new List<Photo>();
            }
            catch
            {
                car.PhotosJson = new List<Photo>();
            }
        }

        // Парсим фичи если они есть
        if (Features.HasValue && Features.Value.ValueKind == JsonValueKind.Array)
        {
            try
            {
                car.FeaturesJson = JsonSerializer.Deserialize<List<Feature>>(Features.Value.GetRawText()) ?? new List<Feature>();
            }
            catch
            {
                car.FeaturesJson = new List<Feature>();
            }
        }

        return car;
    }
}