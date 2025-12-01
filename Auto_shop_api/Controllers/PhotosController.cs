using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_shop_api.Models;

namespace Auto_shop_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PhotosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PhotosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/photos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Photo>>> GetPhotos()
        {
            return await _context.Photos.ToListAsync();
        }

        // GET: api/photos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Photo>> GetPhoto(int id)
        {
            var photo = await _context.Photos.FindAsync(id);

            if (photo == null)
            {
                return NotFound();
            }

            return photo;
        }

        // GET: api/photos/car/5
        [HttpGet("car/{carId}")]
        public async Task<ActionResult<IEnumerable<Photo>>> GetPhotosByCar(int carId)
        {
            return await _context.Photos
                .Where(p => p.CarId == carId)
                .OrderBy(p => p.SortOrder)
                .ToListAsync();
        }

        // POST: api/photos
        [HttpPost]
        public async Task<ActionResult<Photo>> PostPhoto(Photo photo)
        {
            // Если это главное фото, снимаем флаг с других фото этого автомобиля
            if (photo.IsMain)
            {
                var existingMainPhotos = await _context.Photos
                    .Where(p => p.CarId == photo.CarId && p.IsMain)
                    .ToListAsync();

                foreach (var existingPhoto in existingMainPhotos)
                {
                    existingPhoto.IsMain = false;
                }
            }

            _context.Photos.Add(photo);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPhoto", new { id = photo.PhotoId }, photo);
        }

        // POST: api/photos/batch
        [HttpPost("batch")]
        public async Task<ActionResult<IEnumerable<Photo>>> PostPhotos(List<Photo> photos)
        {
            if (photos == null || !photos.Any())
            {
                return BadRequest("No photos provided");
            }

            // Проверяем, есть ли главное фото в пакете
            var mainPhoto = photos.FirstOrDefault(p => p.IsMain);
            if (mainPhoto != null)
            {
                var existingMainPhotos = await _context.Photos
                    .Where(p => p.CarId == mainPhoto.CarId && p.IsMain)
                    .ToListAsync();

                foreach (var existingPhoto in existingMainPhotos)
                {
                    existingPhoto.IsMain = false;
                }
            }

            _context.Photos.AddRange(photos);
            await _context.SaveChangesAsync();

            return Ok(photos);
        }

        // PUT: api/photos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPhoto(int id, Photo photo)
        {
            if (id != photo.PhotoId)
            {
                return BadRequest();
            }

            // Если фото становится главным, снимаем флаг с других фото
            if (photo.IsMain)
            {
                var existingMainPhotos = await _context.Photos
                    .Where(p => p.CarId == photo.CarId && p.IsMain && p.PhotoId != id)
                    .ToListAsync();

                foreach (var existingPhoto in existingMainPhotos)
                {
                    existingPhoto.IsMain = false;
                }
            }

            _context.Entry(photo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PhotoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // PATCH: api/photos/5/setmain
        [HttpPatch("{id}/setmain")]
        public async Task<IActionResult> SetAsMainPhoto(int id)
        {
            var photo = await _context.Photos.FindAsync(id);
            if (photo == null)
            {
                return NotFound();
            }

            // Снимаем флаг с других главных фото
            var existingMainPhotos = await _context.Photos
                .Where(p => p.CarId == photo.CarId && p.IsMain && p.PhotoId != id)
                .ToListAsync();

            foreach (var existingPhoto in existingMainPhotos)
            {
                existingPhoto.IsMain = false;
            }

            photo.IsMain = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/photos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePhoto(int id)
        {
            var photo = await _context.Photos.FindAsync(id);
            if (photo == null)
            {
                return NotFound();
            }

            _context.Photos.Remove(photo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/photos/car/5
        [HttpDelete("car/{carId}")]
        public async Task<IActionResult> DeletePhotosByCar(int carId)
        {
            var photos = await _context.Photos
                .Where(p => p.CarId == carId)
                .ToListAsync();

            if (!photos.Any())
            {
                return NotFound();
            }

            _context.Photos.RemoveRange(photos);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PhotoExists(int id)
        {
            return _context.Photos.Any(e => e.PhotoId == id);
        }
    }
}