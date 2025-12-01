using Auto_shop_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Auto_shop_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CarsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/cars
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Car>>> GetCars(
            [FromQuery] int? brandId,
            [FromQuery] int? modelId,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] int? minYear,
            [FromQuery] int? maxYear,
            [FromQuery] string? transmission,
            [FromQuery] bool? isSold = false)
        {
            var query = _context.Cars.AsQueryable();

            // Фильтры (только по полям самой таблицы cars)
            if (modelId.HasValue)
                query = query.Where(c => c.ModelId == modelId);

            if (minPrice.HasValue)
                query = query.Where(c => c.Price >= minPrice);

            if (maxPrice.HasValue)
                query = query.Where(c => c.Price <= maxPrice);

            if (minYear.HasValue)
                query = query.Where(c => c.ManufactureYear >= minYear);

            if (maxYear.HasValue)
                query = query.Where(c => c.ManufactureYear <= maxYear);

            if (!string.IsNullOrEmpty(transmission))
                query = query.Where(c => c.Transmission == transmission);

            if (isSold.HasValue)
                query = query.Where(c => c.IsSold == isSold);

            return await query.ToListAsync();
        }

        // GET: api/cars/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Car>> GetCar(int id)
        {
            var car = await _context.Cars.FindAsync(id);

            if (car == null)
            {
                return NotFound();
            }

            return car;
        }

        // POST: api/cars
        [HttpPost]
        public async Task<ActionResult<Car>> PostCar(Car car)
        {
            // Проверка уникальности VIN
            if (await _context.Cars.AnyAsync(c => c.Vin == car.Vin))
            {
                return BadRequest("Car with this VIN already exists");
            }

            _context.Cars.Add(car);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCar", new { id = car.CarId }, car);
        }

        // PUT: api/cars/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCar(int id, Car car)
        {
            if (id != car.CarId)
            {
                return BadRequest();
            }

            _context.Entry(car).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CarExists(id))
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

        // PATCH: api/cars/5/sold
        [HttpPatch("{id}/sold")]
        public async Task<IActionResult> MarkAsSold(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null)
            {
                return NotFound();
            }

            car.IsSold = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/cars/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCar(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null)
            {
                return NotFound();
            }

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CarExists(int id)
        {
            return _context.Cars.Any(e => e.CarId == id);
        }
    }
}