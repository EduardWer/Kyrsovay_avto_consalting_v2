using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_shop_api.Models;

namespace Auto_shop_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FavoritesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/favorites
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Favorite>>> GetFavorites()
        {
            return await _context.Favorites.ToListAsync();
        }

        // GET: api/favorites/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Favorite>>> GetFavoritesByUser(int userId)
        {
            return await _context.Favorites
                .Where(f => f.UserId == userId)
                .ToListAsync();
        }

        // GET: api/favorites/5/10
        [HttpGet("{userId}/{carId}")]
        public async Task<ActionResult<Favorite>> GetFavorite(int userId, int carId)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.CarId == carId);

            if (favorite == null)
            {
                return NotFound();
            }

            return favorite;
        }

        // POST: api/favorites
        [HttpPost]
        public async Task<ActionResult<Favorite>> PostFavorite(Favorite favorite)
        {
            // Проверяем, не добавлен ли уже автомобиль в избранное
            var existingFavorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == favorite.UserId && f.CarId == favorite.CarId);

            if (existingFavorite != null)
            {
                return Conflict("Car is already in favorites");
            }

            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFavorite", new { userId = favorite.UserId, carId = favorite.CarId }, favorite);
        }

        // DELETE: api/favorites/5/10
        [HttpDelete("{userId}/{carId}")]
        public async Task<IActionResult> DeleteFavorite(int userId, int carId)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.CarId == carId);

            if (favorite == null)
            {
                return NotFound();
            }

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/favorites/user/5
        [HttpDelete("user/{userId}")]
        public async Task<IActionResult> DeleteFavoritesByUser(int userId)
        {
            var favorites = await _context.Favorites
                .Where(f => f.UserId == userId)
                .ToListAsync();

            if (!favorites.Any())
            {
                return NotFound();
            }

            _context.Favorites.RemoveRange(favorites);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}