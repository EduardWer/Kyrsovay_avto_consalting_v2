using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using Auto_shop_api.Models;
using Auto_shop_site.Models;
using Brand = Auto_shop_site.Models.Brand;
using Car = Auto_shop_site.Models.Car;

public class DealerController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly string _apiBaseUrl = "https://localhost:44347/api";
    private readonly ILogger<DealerController> _logger;

    public DealerController(IHttpClientFactory httpClientFactory, ILogger<DealerController> logger)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri(_apiBaseUrl);
        _logger = logger;
    }

    // GET: /Dealer - таблица автомобилей
    public async Task<IActionResult> Index()
    {
        try
        {
            var response = await _httpClient.GetAsync("CarFullDetails");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var cars = JsonSerializer.Deserialize<List<CarFullDetails>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<CarFullDetails>();

                return View(cars);
            }
            else
            {
                _logger.LogError("Ошибка API: {StatusCode}", response.StatusCode);
                TempData["ErrorMessage"] = "Ошибка при загрузке данных";
                return View(new List<CarFullDetails>());
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при загрузке автомобилей");
            TempData["ErrorMessage"] = $"Ошибка: {ex.Message}";
            return View(new List<CarFullDetails>());
        }
    }

    // POST: /Dealer/SellCar - продажа автомобиля
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SellCar(int carId)
    {
        try
        {
            var markSoldResponse = await _httpClient.PatchAsync($"cars/{carId}/sold", null);

            if (markSoldResponse.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Автомобиль успешно продан!";
            }
            else
            {
                var errorContent = await markSoldResponse.Content.ReadAsStringAsync();
                _logger.LogError("Ошибка при продаже: {StatusCode} - {Error}", markSoldResponse.StatusCode, errorContent);
                TempData["ErrorMessage"] = "Ошибка при продаже автомобиля";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при продаже автомобиля");
            TempData["ErrorMessage"] = $"Ошибка: {ex.Message}";
        }

        return RedirectToAction("Index");
    }
    
    
    
    
    
  
}