using System.ComponentModel.DataAnnotations;

namespace Auto_shop_site.Models;

// Модель для создания автомобиля
public class CarCreateModel
{
    [Required(ErrorMessage = "Бренд обязателен")]
    public int BrandId { get; set; }

    [Required(ErrorMessage = "Модель обязательна")]
    public int ModelId { get; set; }

    [Required(ErrorMessage = "Поколение обязательно")]
    public int GenerationId { get; set; }

    [Required(ErrorMessage = "VIN обязателен")]
    [StringLength(17, MinimumLength = 5, ErrorMessage = "VIN должен быть от 5 до 17 символов")]
    public string Vin { get; set; }

    [Required(ErrorMessage = "Год выпуска обязателен")]
    [Range(1990, 2025, ErrorMessage = "Год выпуска должен быть между 1990 и 2025")]
    public int ManufactureYear { get; set; } = 2020;

    [Required(ErrorMessage = "Пробег обязателен")]
    [Range(0, int.MaxValue, ErrorMessage = "Пробег не может быть отрицательным")]
    public int Mileage { get; set; } = 50000;

    [Required(ErrorMessage = "Цвет обязателен")]
    public string Color { get; set; } = "Black";

    [Required(ErrorMessage = "Цена обязательна")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше 0")]
    public decimal Price { get; set; } = 25000;

    [Required(ErrorMessage = "Объем двигателя обязателен")]
    [Range(0.1, 10.0, ErrorMessage = "Объем двигателя должен быть между 0.1 и 10.0")]
    public double EngineVolume { get; set; } = 2.0;

    [Required(ErrorMessage = "Мощность обязательна")]
    [Range(1, 2000, ErrorMessage = "Мощность должна быть между 1 и 2000 л.с.")]
    public int PowerHp { get; set; } = 150;

    [Required(ErrorMessage = "Коробка передач обязательна")]
    public string Transmission { get; set; } = "Automatic";

    [Required(ErrorMessage = "Привод обязателен")]
    public string DriveType { get; set; } = "FWD";

    [Required(ErrorMessage = "Заголовок объявления обязателен")]
    [StringLength(100, ErrorMessage = "Заголовок не должен превышать 100 символов")]
    public string Title { get; set; }

    public string Description { get; set; }

    // Списки для выпадающих списков
    public List<BrandDto> Brands { get; set; } = new();
    public List<ModelDto> Models { get; set; } = new();
    public List<GenerationDto> Generations { get; set; } = new();
}

// DTO модели
public class BrandDto
{
    public int BrandId { get; set; }
    public string BrandName { get; set; }
    public string Country { get; set; }
}

public class ModelDto
{
    public int ModelId { get; set; }
    public int BrandId { get; set; }
    public string ModelName { get; set; }
    public string VehicleType { get; set; }
}

public class GenerationDto
{
    public int GenerationId { get; set; }
    public int ModelId { get; set; }
    public string GenerationName { get; set; }
    public int ProductionStart { get; set; }
    public int ProductionEnd { get; set; }
}

public class AdDto
{
    public int AdId { get; set; }
    public int CarId { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; }
    public bool IsActive { get; set; }
    public DateTime PublishedAt { get; set; }
    public int ViewsCount { get; set; }
}