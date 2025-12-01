using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;
using Auto_shop_api.Models;

namespace Auto_shop_site.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AccountController> _logger;
        private readonly string _apiBaseUrl;

        public AccountController(HttpClient httpClient, ILogger<AccountController> logger, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiBaseUrl = "https://localhost:44347/api";
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }




















        // GET: /Account/Profile/Edit
[HttpGet]
public async Task<IActionResult> Edit()
{
    try
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login");
        }

        var apiUrl = $"https://localhost:44347/api/users/{userId}";
        var response = await _httpClient.GetAsync(apiUrl);
        
        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var user = JsonSerializer.Deserialize<User>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (user != null)
            {
                var profileModel = new ProfileViewModel
                {
                    Email = user.Email,
                    Phone = user.Phone,
                    FullName = user.FullName,
                    City = user.City,
                    CreatedAt = user.CreatedAt
                };

                return View(profileModel);
            }
        }
        
        TempData["Error"] = "Не удалось загрузить данные для редактирования";
        return RedirectToAction("Profile");
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Ошибка при загрузке данных для редактирования");
        TempData["Error"] = "Произошла ошибка при загрузке данных";
        return RedirectToAction("Profile");
    }
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(ProfileViewModel model)
{
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    try
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login");
        }

        var apiUrl = $"https://localhost:44347/api/users/{userId}";
        
        // Получаем текущие данные пользователя
        var currentUserResponse = await _httpClient.GetAsync(apiUrl);
        if (!currentUserResponse.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, "Не удалось загрузить текущие данные пользователя");
            return View(model);
        }

        var currentUserJson = await currentUserResponse.Content.ReadAsStringAsync();
        var currentUser = JsonSerializer.Deserialize<User>(currentUserJson, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (currentUser == null)
        {
            ModelState.AddModelError(string.Empty, "Пользователь не найден");
            return View(model);
        }

        // Создаем полный объект для PUT запроса
        var updateData = new
        {
            userId = currentUser.UserId,
            email = currentUser.Email,
            phone = model.Phone,
            fullName = model.FullName,
            userType = currentUser.UserType,
            password = currentUser.Password,
            city = model.City,
            createdAt = currentUser.CreatedAt.ToUniversalTime() // Преобразуем в UTC
        };

        var json = JsonSerializer.Serialize(updateData, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Используем PUT запрос
        var response = await _httpClient.PutAsync(apiUrl, content);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Профиль успешно обновлен";
            return RedirectToAction("Profile");
        }
        else
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogError("Ошибка API: {StatusCode} - {Error}", response.StatusCode, errorContent);
            ModelState.AddModelError(string.Empty, "Ошибка при обновлении профиля");
            return View(model);
        }
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Ошибка при обновлении профиля");
        ModelState.AddModelError(string.Empty, "Произошла ошибка при обновлении профиля");
        return View(model);
    }
}

[HttpGet]
public IActionResult ChangePassword()
{
    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
{
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    try
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login");
        }

        var apiUrl = $"https://localhost:44347/api/users/{userId}";

        // Получаем текущие данные пользователя
        var currentUserResponse = await _httpClient.GetAsync(apiUrl);
        if (!currentUserResponse.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, "Не удалось загрузить данные пользователя");
            return View(model);
        }

        var currentUserJson = await currentUserResponse.Content.ReadAsStringAsync();
        var currentUser = JsonSerializer.Deserialize<User>(currentUserJson, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (currentUser == null)
        {
            ModelState.AddModelError(string.Empty, "Пользователь не найден");
            return View(model);
        }

        // Проверяем старый пароль
        if (currentUser.Password != model.OldPassword)
        {
            ModelState.AddModelError("OldPassword", "Неверный текущий пароль");
            return View(model);
        }

        // Создаем полный объект для PUT запроса с новым паролем
        var updateData = new
        {
            userId = currentUser.UserId,
            email = currentUser.Email,
            phone = currentUser.Phone,
            fullName = currentUser.FullName,
            userType = currentUser.UserType,
            password = model.NewPassword, // Новый пароль
            city = currentUser.City,
            createdAt = currentUser.CreatedAt.ToUniversalTime() // Преобразуем в UTC
        };

        var json = JsonSerializer.Serialize(updateData, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Используем PUT запрос
        var response = await _httpClient.PutAsync(apiUrl, content);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Пароль успешно изменен";
            return RedirectToAction("Profile");
        }
        else
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogError("Ошибка API при смене пароля: {StatusCode} - {Error}", response.StatusCode, errorContent);
            ModelState.AddModelError(string.Empty, "Ошибка при изменении пароля");
            return View(model);
        }
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Ошибка при изменении пароля");
        ModelState.AddModelError(string.Empty, "Произошла ошибка при изменении пароля");
        return View(model);
    }
}















// Вспомогательный метод для обновления claims
private async Task UpdateUserClaims(string fullName)
{
    var identity = (ClaimsIdentity)User.Identity;
    var nameClaim = identity.FindFirst(ClaimTypes.Name);
    if (nameClaim != null)
    {
        identity.RemoveClaim(nameClaim);
        identity.AddClaim(new Claim(ClaimTypes.Name, fullName));
    }
    
    // Обновляем аутентификационные куки
    await HttpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(identity),
        new AuthenticationProperties { IsPersistent = true }
    );
}



















private async Task UpdateUserClaims(UserApiModel user)
{
    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Name, user.FullName),
        new Claim(ClaimTypes.Role, user.UserType)
    };

    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    
    var authProperties = new AuthenticationProperties
    {
        IsPersistent = true
    };

    await HttpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(claimsIdentity),
        authProperties);
}
















        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                try
                {
                    // Получаем всех пользователей из API
                    var response = await _httpClient.GetAsync($"{_apiBaseUrl}/Users");
                    
                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        var users = JsonSerializer.Deserialize<List<UserApiModel>>(responseContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                        // Ищем пользователя по email и паролю
                        var user = users?.FirstOrDefault(u => 
                            u.Email == model.Email && u.Password == model.Password);

                        if (user != null)
                        {
                            // Создаем claims для аутентификации
                            var claims = new List<Claim>
                            {
                                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                                new Claim(ClaimTypes.Email, user.Email),
                                new Claim(ClaimTypes.Name, user.FullName),
                                new Claim(ClaimTypes.Role,user.UserType )
                            };

                            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            
                            var authProperties = new AuthenticationProperties
                            {
                                IsPersistent = false
                            };

                            await HttpContext.SignInAsync(
                                CookieAuthenticationDefaults.AuthenticationScheme,
                                new ClaimsPrincipal(claimsIdentity),
                                authProperties);

                            _logger.LogInformation("Пользователь {Email} вошел в систему.", model.Email);

                            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                            {
                                return Redirect(returnUrl);
                            }
                            else
                            {
                                return RedirectToAction("Index", "Home");
                            }
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "Неверный email или пароль.");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Ошибка подключения к серверу.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при входе пользователя {Email}", model.Email);
                    ModelState.AddModelError(string.Empty, "Произошла ошибка при входе. Попробуйте позже.");
                }
            }

            return View(model);
        }
        
        
        
        
        
        
        
        
        
        
        
        

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
                if (string.IsNullOrEmpty(userId))
                {
                    return RedirectToAction("Login");
                }

                // Получаем данные пользователя из API
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/Users/{userId}");
        
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var user = JsonSerializer.Deserialize<UserApiModel>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (user != null)
                    {
                        var profileModel = new ProfileViewModel
                        {
                            Email = user.Email,
                            Phone = user.Phone,
                            FullName = user.FullName,
                            City = user.City,
                            CreatedAt = user.CreatedAt
                        };

                        return View(profileModel);
                    }
                }
        
                TempData["Error"] = "Не удалось загрузить данные профиля";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке профиля пользователя {UserId}", 
                    User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                TempData["Error"] = "Произошла ошибка при загрузке профиля";
                return RedirectToAction("Index", "Home");
            }
        }
        
        
        
        
        
        
        
        

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Сначала проверяем, нет ли пользователя с таким email
                    var usersResponse = await _httpClient.GetAsync($"{_apiBaseUrl}/Users");
                    if (usersResponse.IsSuccessStatusCode)
                    {
                        var usersContent = await usersResponse.Content.ReadAsStringAsync();
                        var existingUsers = JsonSerializer.Deserialize<List<UserApiModel>>(usersContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                        if (existingUsers?.Any(u => u.Email == model.Email) == true)
                        {
                            ModelState.AddModelError("Email", "Пользователь с таким email уже существует.");
                            return View(model);
                        }
                    }

                    // Создаем нового пользователя
                    var newUser = new UserApiModel
                    {
                        Email = model.Email,
                        Phone = model.Phone,
                        FullName = model.FullName,
                        UserType = "private",
                        Password = model.Password,
                        City = model.City,
                        CreatedAt = DateTime.UtcNow,
                        Advertisements = new List<object>(),
                        Favorites = new List<object>()
                    };

                    var json = JsonSerializer.Serialize(newUser, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });
                    
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    // Отправляем POST запрос для создания пользователя
                    var response = await _httpClient.PostAsync($"{_apiBaseUrl}/Users", content);

                    if (response.IsSuccessStatusCode)
                    {
                        // Получаем созданного пользователя с ID
                        var responseContent = await response.Content.ReadAsStringAsync();
                        var createdUser = JsonSerializer.Deserialize<UserApiModel>(responseContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                        // Автоматически входим после регистрации
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, createdUser.UserId.ToString()),
                            new Claim(ClaimTypes.Email, createdUser.Email),
                            new Claim(ClaimTypes.Name, createdUser.FullName)
                        };

                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        
                        await HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            new ClaimsPrincipal(claimsIdentity));

                        _logger.LogInformation("Пользователь {Email} зарегистрировался и вошел в систему.", model.Email);

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Ошибка при создании пользователя.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при регистрации пользователя {Email}", model.Email);
                    ModelState.AddModelError(string.Empty, "Произошла ошибка при регистрации. Попробуйте позже.");
                }
            }

            return View(model);
        }

      
        

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            _logger.LogInformation("Пользователь вышел из системы.");
            return RedirectToAction("Index", "Home");
        }
    }
    

    // Модели для API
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

    // Модели для представлений (остаются без изменений)
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email обязателен для заполнения")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль обязателен для заполнения")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Email обязателен для заполнения")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Телефон обязателен для заполнения")]
        [Phone(ErrorMessage = "Некорректный формат телефона")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "ФИО обязательно для заполнения")]
        [Display(Name = "ФИО")]
        public string FullName { get; set; }

        

        [Required(ErrorMessage = "Пароль обязателен для заполнения")]
        [StringLength(100, ErrorMessage = "Пароль должен содержать от {2} до {1} символов", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Город обязателен для заполнения")]
        [Display(Name = "Город")]
        public string City { get; set; }
    }
    
    
    
    public class ProfileViewModel
    {
        public string Email { get; set; }
        public string Phone { get; set; }
        public string FullName { get; set; }
        public string City { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Текущий пароль обязателен")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Новый пароль обязателен")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен быть от 6 до 100 символов")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Подтверждение пароля обязательно")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; }
    }

   
}