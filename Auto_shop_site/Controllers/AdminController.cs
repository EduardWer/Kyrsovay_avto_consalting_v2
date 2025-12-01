using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Auto_shop_api.Models;
using Car = Auto_shop_site.Models.Car;
using User = Auto_shop_site.Models.User;

namespace Auto_shop_site.Controllers
{
    [Authorize(Roles = "admin")]
    public class AdminController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IHttpClientFactory httpClientFactory, ILogger<AdminController> logger, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient();
            _logger = logger;
            // Устанавливаем BaseAddress один раз
            _httpClient.BaseAddress = new Uri("https://localhost:44347/api/");
        }
        
        [HttpGet]
        public async Task<IActionResult> Statistics()
        {
            try
            {
                // Получаем данные о покупках (относительный URL)
                var purchasesResponse = await _httpClient.GetAsync("purchases");
                var purchases = new List<Purchase>();

                if (purchasesResponse.IsSuccessStatusCode)
                {
                    var purchasesContent = await purchasesResponse.Content.ReadAsStringAsync();
                    purchases = JsonSerializer.Deserialize<List<Purchase>>(purchasesContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<Purchase>();
                }

                // Получаем данные о пользователях (относительный URL)
                var usersResponse = await _httpClient.GetAsync("users");
                var users = new List<User>();

                if (usersResponse.IsSuccessStatusCode)
                {
                    var usersContent = await usersResponse.Content.ReadAsStringAsync();
                    users = JsonSerializer.Deserialize<List<User>>(usersContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<User>();
                }

                // Получаем данные о автомобилях (относительный URL)
                var carsResponse = await _httpClient.GetAsync("cars");
                var cars = new List<Models.Car>();

                if (carsResponse.IsSuccessStatusCode)
                {
                    var carsContent = await carsResponse.Content.ReadAsStringAsync();
                    cars = JsonSerializer.Deserialize<List<Car>>(carsContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<Car>();
                }

                // Формируем модель статистики
                var statistics = new StatisticsViewModel
                {
                    TotalPurchases = purchases.Count,
                    TotalRevenue = purchases.Sum(p => p.FinalPrice),
                    AveragePurchasePrice = purchases.Any() ? purchases.Average(p => p.FinalPrice) : 0,
                    TotalUsers = users.Count,
                    TotalCars = cars.Count,
                    RecentPurchases = purchases.Take(10).Select(p => new PurchaseViewModel
                    {
                        PurchaseId = p.PurchaseId,
                        CarBrand = "Неизвестно",
                        CarModel = "Неизвестно",
                        BuyerName = "Неизвестно",
                        SellerName = "Неизвестно",
                        FinalPrice = p.FinalPrice,
                        PurchaseDate = p.PurchaseDate,
                        Status = p.Status
                    }).ToList(),

                    BrandStatistics = new List<BrandStatistic>(),
                    MonthlyStatistics = purchases
                        .GroupBy(p => new { p.PurchaseDate.Year, p.PurchaseDate.Month })
                        .Select(g => new MonthlyStatistic
                        {
                            Year = g.Key.Year,
                            Month = g.Key.Month,
                            SalesCount = g.Count(),
                            TotalRevenue = g.Sum(p => p.FinalPrice)
                        })
                        .OrderByDescending(m => m.Year)
                        .ThenByDescending(m => m.Month)
                        .ToList(),
                    UserTypeStatistics = users
                        .GroupBy(u => u.UserType)
                        .Select(g => new UserTypeStatistic
                        {
                            UserType = g.Key,
                            Count = g.Count()
                        })
                        .ToList()
                };

                return View(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке статистики");
                TempData["Error"] = "Произошла ошибка при загрузке статистики";
                return View(new StatisticsViewModel());
            }
        }

        // GET: /Admin/Users
        [HttpGet]
        public async Task<IActionResult> Users()
        {
            try
            {
                var response = await _httpClient.GetAsync("users");
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var users = JsonSerializer.Deserialize<List<User>>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    var userViewModels = users?.Select(u => new UserViewModel
                    {
                        UserId = u.UserId,
                        Email = u.Email,
                        Phone = u.Phone,
                        FullName = u.FullName,
                        UserType = u.UserType,
                        City = u.City,
                        CreatedAt = u.CreatedAt,
                        AdvertisementsCount = 0,
                        FavoritesCount = 0
                    }).ToList();

                    return View(userViewModels ?? new List<UserViewModel>());
                }
                else
                {
                    TempData["Error"] = "Не удалось загрузить список пользователей";
                    return View(new List<UserViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке списка пользователей");
                TempData["Error"] = "Произошла ошибка при загрузке данных";
                return View(new List<UserViewModel>());
            }
        }

[HttpGet]
public async Task<IActionResult> EditUser(int id)
{
    try
    {
        var response = await _httpClient.GetAsync($"users/{id}");
    
        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var user = JsonSerializer.Deserialize<User>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (user != null)
            {
                var editModel = new EditUserViewModel
                {
                    UserId = user.UserId,
                    Email = user.Email,
                    Phone = user.Phone,
                    FullName = user.FullName,
                    UserType = user.UserType,
                    City = user.City
                };

                return View(editModel);
            }
        }

        TempData["Error"] = "Пользователь не найден";
        return RedirectToAction("Users");
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Ошибка при загрузке пользователя {UserId} для редактирования", id);
        TempData["Error"] = "Произошла ошибка при загрузке данных";
        return RedirectToAction("Users");
    }
}

// POST: /Admin/Users/Edit
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> EditUser(EditUserViewModel model)
{
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    try
    {
        // Сначала получаем текущие данные пользователя чтобы получить текущий пароль
        var currentUserResponse = await _httpClient.GetAsync($"users/{model.UserId}");
        if (!currentUserResponse.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, "Не удалось загрузить текущие данные пользователя");
            return View(model);
        }

        var currentUserContent = await currentUserResponse.Content.ReadAsStringAsync();
        var currentUser = JsonSerializer.Deserialize<User>(currentUserContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (currentUser == null)
        {
            ModelState.AddModelError(string.Empty, "Пользователь не найден");
            return View(model);
        }

        // Создаем полный объект пользователя для обновления ВКЛЮЧАЯ ТЕКУЩИЙ ПАРОЛЬ
        var updatedUser = new
        {
            userId = model.UserId,
            email = model.Email,
            phone = model.Phone,
            fullName = model.FullName,
            userType = model.UserType,
            password = currentUser.Password, // Сохраняем текущий пароль без изменений
            city = model.City
        };

        var json = JsonSerializer.Serialize(updatedUser, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Используем PUT запрос для обновления
        var response = await _httpClient.PutAsync($"users/{model.UserId}", content);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Данные пользователя успешно обновлены";
            return RedirectToAction("Users");
        }
        else
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogError("Ошибка при обновлении пользователя: {StatusCode} - {Error}", response.StatusCode, errorContent);
            
            ModelState.AddModelError(string.Empty, "Ошибка при обновлении данных пользователя");
            return View(model);
        }
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Ошибка при обновлении пользователя {UserId}", model.UserId);
        ModelState.AddModelError(string.Empty, "Произошла ошибка при обновлении данных");
        return View(model);
    }
}
        
        

      
    }

    // Модели для представлений
    public class UserViewModel
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string UserType { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int AdvertisementsCount { get; set; }
        public int FavoritesCount { get; set; }
    }

    public class EditUserViewModel
    {
        public int UserId { get; set; }
    
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        public string Email { get; set; }
    
        public string Phone { get; set; }
    
        [Required(ErrorMessage = "ФИО обязательно")]
        public string FullName { get; set; }
    
        [Required(ErrorMessage = "Тип пользователя обязателен")]
        public string UserType { get; set; }
    
        public string City { get; set; }
    }

    // Модели для статистики
    public class StatisticsViewModel
    {
        public int TotalPurchases { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AveragePurchasePrice { get; set; }
        public int TotalUsers { get; set; }
        public int TotalCars { get; set; }
        public List<PurchaseViewModel> RecentPurchases { get; set; } = new();
        public List<BrandStatistic> BrandStatistics { get; set; } = new();
        public List<MonthlyStatistic> MonthlyStatistics { get; set; } = new();
        public List<UserTypeStatistic> UserTypeStatistics { get; set; } = new();
    }

    public class PurchaseViewModel
    {
        public int PurchaseId { get; set; }
        public string CarBrand { get; set; } = string.Empty;
        public string CarModel { get; set; } = string.Empty;
        public string BuyerName { get; set; } = string.Empty;
        public string SellerName { get; set; } = string.Empty;
        public decimal FinalPrice { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class BrandStatistic
    {
        public string BrandName { get; set; } = string.Empty;
        public int SalesCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AveragePrice { get; set; }
    }

    public class MonthlyStatistic
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName => GetMonthName(Month);
        public int SalesCount { get; set; }
        public decimal TotalRevenue { get; set; }

        private string GetMonthName(int month)
        {
            return month switch
            {
                1 => "Январь",
                2 => "Февраль",
                3 => "Март",
                4 => "Апрель",
                5 => "Май",
                6 => "Июнь",
                7 => "Июль",
                8 => "Август",
                9 => "Сентябрь",
                10 => "Октябрь",
                11 => "Ноябрь",
                12 => "Декабрь",
                _ => "Неизвестно"
            };
        }
    }

    public class UserTypeStatistic
    {
        public string UserType { get; set; } = string.Empty;
        public string UserTypeDisplayName => UserType switch
        {
            "admin" => "Администратор",
            "dealer" => "Дилер", 
            "user" => "Пользователь",
            _ => UserType
        };
        public int Count { get; set; }
    }
}