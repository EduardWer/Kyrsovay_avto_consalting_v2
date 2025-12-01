using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

public class CreateCarViewModel
{
    // Основные данные
    [Required(ErrorMessage = "VIN обязателен")]
    [StringLength(17, MinimumLength = 17, ErrorMessage = "VIN должен содержать 17 символов")]
    [Display(Name = "VIN номер")]
    public string Vin { get; set; } = string.Empty;

    [Required(ErrorMessage = "Год выпуска обязателен")]
    [Range(1990, 2025, ErrorMessage = "Год должен быть между 1990 и 2025")]
    [Display(Name = "Год выпуска")]
    public int ManufactureYear { get; set; } = DateTime.Now.Year;

    [Required(ErrorMessage = "Пробег обязателен")]
    [Range(0, 1000000, ErrorMessage = "Пробег должен быть от 0 до 1,000,000 км")]
    [Display(Name = "Пробег (км)")]
    public int Mileage { get; set; }

    [Required(ErrorMessage = "Цена обязательна")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше 0")]
    [Display(Name = "Цена (руб)")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Объем двигателя обязателен")]
    [Range(0.5, 10.0, ErrorMessage = "Объем двигателя должен быть от 0.5 до 10.0 л")]
    [Display(Name = "Объем двигателя (л)")]
    public double EngineVolume { get; set; }

    [Required(ErrorMessage = "Мощность обязательна")]
    [Range(1, 2000, ErrorMessage = "Мощность должна быть от 1 до 2000 л.с.")]
    [Display(Name = "Мощность (л.с.)")]
    public int PowerHp { get; set; }

    [Required(ErrorMessage = "Описание обязательно")]
    [StringLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    // Выбор из существующих
    [Required(ErrorMessage = "Выберите марку")]
    [Display(Name = "Марка")]
    public string SelectedBrand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Выберите модель")]
    [Display(Name = "Модель")]
    public string SelectedModel { get; set; } = string.Empty;

    [Display(Name = "Поколение")]
    public string? SelectedGeneration { get; set; }

    [Required(ErrorMessage = "Выберите трансмиссию")]
    [Display(Name = "Коробка передач")]
    public string SelectedTransmission { get; set; } = string.Empty;

    [Required(ErrorMessage = "Выберите привод")]
    [Display(Name = "Привод")]
    public string SelectedDriveType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Выберите цвет")]
    [Display(Name = "Цвет")]
    public string SelectedColor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Выберите тип кузова")]
    [Display(Name = "Тип кузова")]
    public string SelectedVehicleType { get; set; } = string.Empty;

    // Списки для выбора
    public List<SelectListItem> Brands { get; set; } = new List<SelectListItem>();
    public List<SelectListItem> Models { get; set; } = new List<SelectListItem>();
    public List<SelectListItem> Generations { get; set; } = new List<SelectListItem>();
    public List<SelectListItem> Transmissions { get; set; } = new List<SelectListItem>();
    public List<SelectListItem> DriveTypes { get; set; } = new List<SelectListItem>();
    public List<SelectListItem> Colors { get; set; } = new List<SelectListItem>();
    public List<SelectListItem> VehicleTypes { get; set; } = new List<SelectListItem>();
    public List<SelectListItem> Years { get; set; } = new List<SelectListItem>();
}