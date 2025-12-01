// Controllers/FavoritesController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
using Auto_shop_api.Models;
using Auto_shop_site.Models;
using Favorite = Auto_shop_api.Models.Favorite;

[Authorize]
public class FavoritesController : Controller
{
    private readonly HttpClient _httpClient;

    public FavoritesController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("https://localhost:44347/");
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            // Получаем избранное
            var favoritesResponse = await _httpClient.GetAsync("api/Favorites");
            var favoritesJson = await favoritesResponse.Content.ReadAsStringAsync();
            var favorites = JsonSerializer.Deserialize<List<Favorite>>(favoritesJson, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            }) ?? new List<Favorite>();

            // Получаем объявления
            var adsResponse = await _httpClient.GetAsync("api/Advertisements");
            var adsJson = await adsResponse.Content.ReadAsStringAsync();
            var advertisements = JsonSerializer.Deserialize<List<Advertisement>>(adsJson, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            }) ?? new List<Advertisement>();

            // Фильтруем избранное текущего пользователя и объединяем с объявлениями
            var userFavorites = favorites.Where(f => f.UserId == userId).ToList();
            var favoriteViewModels = new List<FavoriteViewModel>();

            foreach (var favorite in userFavorites)
            {
                var ad = advertisements.FirstOrDefault(a => a.CarId == favorite.CarId);
                if (ad != null)
                {
                    favoriteViewModels.Add(new FavoriteViewModel
                    {
                        CarId = favorite.CarId,
                        Title = ad.Title,
                        Price = 0, // Добавьте получение цены из API Cars если нужно
                        IsActive = ad.IsActive,
                        ViewsCount = ad.ViewsCount,
                        PublishedAt = ad.PublishedAt,
                        AddedAt = favorite.AddedAt,
                        AdId = ad.AdId
                    });
                }
            }

            return View(favoriteViewModels);
        }
        catch (Exception ex)
        {
           
            return View(new List<FavoriteViewModel>());
        }
    }

    [HttpPost]
    public async Task<IActionResult> RemoveFromFavorites(int carId)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var response = await _httpClient.DeleteAsync($"api/Favorites/{userId}/{carId}");
            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true, message = "Удалено из избранного" });
            }
            else
            {
                return Json(new { 
                    success = false, 
                    message = $"Не удалось удалить из избранного. Статус: {response.StatusCode}" 
                });
            }
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = $"Ошибка: {ex.Message}" });
        }
    }
}