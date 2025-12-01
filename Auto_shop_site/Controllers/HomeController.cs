using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Auto_shop_site.Models;

namespace Auto_shop_site.Controllers;

public class HomeController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IHttpClientFactory httpClientFactory, ILogger<HomeController> logger)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("https://localhost:44347/api");
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            // Загружаем автомобили
            var carsResponse = await _httpClient.GetAsync("api/CarFullDetails");
            
            if (carsResponse.IsSuccessStatusCode)
            {
                var json = await carsResponse.Content.ReadAsStringAsync();
                var cars = JsonSerializer.Deserialize<List<Car>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                // Фильтруем только непроданные автомобили
                cars = cars?.Where(c => !c.IsSold).ToList() ?? new List<Car>();
                _logger.LogInformation("Loaded {Count} cars from API", cars.Count);
                
                // Загружаем бренды из API
                List<Brand> brands = new List<Brand>();
                try
                {
                    var brandsResponse = await _httpClient.GetAsync("api/Brands");
                    
                    if (brandsResponse.IsSuccessStatusCode)
                    {
                        var brandsJson = await brandsResponse.Content.ReadAsStringAsync();
                        brands = JsonSerializer.Deserialize<List<Brand>>(brandsJson, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<Brand>();
                        
                        _logger.LogInformation("Loaded {Count} brands from API", brands.Count);
                    }
                    else
                    {
                        _logger.LogWarning("Brands API returned status: {StatusCode}", brandsResponse.StatusCode);
                    }
                }
                catch (Exception brandsEx)
                {
                    _logger.LogWarning(brandsEx, "Failed to load brands from API");
                }
                
                // Передаем бренды через ViewBag
                ViewBag.Brands = brands;
                
                return View(cars);
            }
            else
            {
                _logger.LogWarning("Cars API returned status: {StatusCode}", carsResponse.StatusCode);
                ViewBag.Error = "Ошибка загрузки данных автомобилей";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading data from API");
            ViewBag.Error = "Ошибка загрузки данных";
        }
        
        ViewBag.Brands = new List<Brand>();
        return View(new List<Car>());
    }

    public IActionResult Privacy()
    {
        return View();
    }
    
    public IActionResult About()
    {
        return View();
    }
    
    public IActionResult Contacts()
    {
        return View();
    }
    
    public IActionResult Reviews()
    {
        return View();
    }

    public async Task<IActionResult> Brands()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/Brands");
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var brands = JsonSerializer.Deserialize<List<Brand>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                return View(brands ?? new List<Brand>());
            }
            else
            {
                _logger.LogWarning("Brands API returned status: {StatusCode}", response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading brands");
        }
        
        return View(new List<Brand>());
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}