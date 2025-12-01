using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text;
using Auto_shop_site.Models;

namespace Auto_shop_site.Controllers
{
    public class CarController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CarController> _logger;

        public CarController(IHttpClientFactory httpClientFactory, ILogger<CarController> logger)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:44347/api/");
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"CarFullDetails/{id}");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var car = JsonSerializer.Deserialize<CarFullDetails>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    // Проверяем, добавлен ли автомобиль в избранное
                    ViewBag.IsFavorite = await CheckIfFavorite(id);
                    
                    return View(car);
                }
                
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке автомобиля {CarId}", id);
                return View("Error");
            }
        }

        // POST: Добавление в избранное
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToFavorite(int carId)
        {
            try
            {
                // TODO: Заменить на реальный ID пользователя из системы аутентификации
                var currentUserId = GetCurrentUserId(); 
                
                var favorite = new Favorite
                {
                    UserId = Convert.ToInt32(currentUserId),
                    CarId = carId,
                    AddedAt = DateTime.UtcNow
                };

                var json = JsonSerializer.Serialize(favorite, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
                
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("favorites", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Автомобиль добавлен в избранное";
                }
                else
                {
                    TempData["ErrorMessage"] = "Ошибка при добавлении в избранное";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении автомобиля {CarId} в избранное", carId);
                TempData["ErrorMessage"] = "Произошла ошибка при добавлении в избранное";
            }

            return RedirectToAction("Detail", new { id = carId });
        }

        // POST: Удаление из избранного
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromFavorite(int carId)
        {
            try
            {
                // TODO: Заменить на реальный ID пользователя из системы аутентификации
                var currentUserId = GetCurrentUserId();

                var response = await _httpClient.DeleteAsync($"favorites/{currentUserId}/{carId}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Автомобиль удален из избранного";
                }
                else
                {
                    TempData["ErrorMessage"] = "Ошибка при удалении из избранного";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении автомобиля {CarId} из избранного", carId);
                TempData["ErrorMessage"] = "Произошла ошибка при удалении из избранного";
            }

            return RedirectToAction("Detail", new { id = carId });
        }

        // Проверка, добавлен ли автомобиль в избранное
        private async Task<bool> CheckIfFavorite(int carId)
        {
            try
            {
                // TODO: Заменить на реальный ID пользователя из системы аутентификации
                var currentUserId = GetCurrentUserId();

                var response = await _httpClient.GetAsync($"favorites/{currentUserId}/{carId}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
        

        // Временный метод - замени на реальный способ получения ID пользователя
        protected string GetCurrentUserId()
        {
            string currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return currentUserId;
        }
    }
}