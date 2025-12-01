using System.ComponentModel.DataAnnotations;

namespace Auto_shop_site.Models
{
    // Основная модель для единой админ-панели
    
    

    public class RecentPurchaseViewModel
    {
        public string CarInfo { get; set; }
        public string Buyer { get; set; }
        public decimal Price { get; set; }
        public DateTime Date { get; set; }
    }

    public class TopBrandViewModel
    {
        public string Name { get; set; }
        public int CarCount { get; set; }
        public string Country { get; set; }
    }

    // Модели для таблиц
    public class UserViewModel
    {
        public int UserId { get; set; }
        public string DisplayId { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string FullName { get; set; }
        public string UserType { get; set; }
        public string City { get; set; }
        public DateTime CreatedDate { get; set; }
        public int AdvertisementsCount { get; set; }
        public int FavoritesCount { get; set; }
    }

    public class CarViewModel
    {
        public int CarId { get; set; }
        public string DisplayId { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Color { get; set; }
        public decimal Price { get; set; }
        public int Mileage { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Transmission { get; set; }
        public string DriveType { get; set; }
        public string EngineInfo { get; set; }
        public string Vin { get; set; }
    }

    

  
    

    public class PurchaseViewModel
    {
        public int PurchaseId { get; set; }
        public string CarBrand { get; set; }
        public string CarModel { get; set; }
        public string BuyerName { get; set; }
        public string SellerName { get; set; }
        public decimal FinalPrice { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Status { get; set; }
    }

    // API модели
    public class UserApiModel
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string FullName { get; set; }
        public string UserType { get; set; }
        public string Password { get; set; }
        public string City { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<object> Advertisements { get; set; } = new List<object>();
        public List<object> Favorites { get; set; } = new List<object>();
    }

    public class CarApiModel
    {
        public int CarId { get; set; }
        public int ModelId { get; set; }
        public int GenerationId { get; set; }
        public string Vin { get; set; }
        public int ManufactureYear { get; set; }
        public int Mileage { get; set; }
        public string Color { get; set; }
        public decimal Price { get; set; }
        public decimal EngineVolume { get; set; }
        public int PowerHp { get; set; }
        public string Transmission { get; set; }
        public string DriveType { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsSold { get; set; }
        public ModelApiModel Model { get; set; }
        public GenerationApiModel Generation { get; set; }
    }

    public class BrandApiModel
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public string Country { get; set; }
        public string Class { get; set; }
        public string Description { get; set; }
        public decimal MinPrice { get; set; }
        public int CarCount { get; set; }
        public string LogoUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<ModelApiModel> Models { get; set; } = new List<ModelApiModel>();
    }

    public class ModelApiModel
    {
        public int ModelId { get; set; }
        public int BrandId { get; set; }
        public string ModelName { get; set; }
        public string VehicleType { get; set; }
        public BrandApiModel Brand { get; set; }
        public List<GenerationApiModel> Generations { get; set; } = new List<GenerationApiModel>();
    }

    public class GenerationApiModel
    {
        public int GenerationId { get; set; }
        public int ModelId { get; set; }
        public string GenerationName { get; set; }
        public int ProductionStart { get; set; }
        public int? ProductionEnd { get; set; }
    }

    public class FeatureApiModel
    {
        public int FeatureId { get; set; }
        public string FeatureName { get; set; }
        public string FeatureType { get; set; }
        public List<CarFeatureApiModel> CarFeatures { get; set; } = new List<CarFeatureApiModel>();
    }

    public class CarFeatureApiModel
    {
        public int CarId { get; set; }
        public int FeatureId { get; set; }
        public string FeatureValue { get; set; }
    }

    
}