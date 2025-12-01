using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_shop_api.Models;

namespace Auto_shop_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarFeaturesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CarFeaturesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/carfeatures
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarFeature>>> GetCarFeatures()
        {
            return await _context.CarFeatures.ToListAsync();
        }

        // GET: api/carfeatures/car/5
        [HttpGet("car/{carId}")]
        public async Task<ActionResult<IEnumerable<CarFeature>>> GetCarFeaturesByCar(int carId)
        {
            return await _context.CarFeatures
                .Where(cf => cf.CarId == carId)
                .ToListAsync();
        }

        // GET: api/carfeatures/5/10
        [HttpGet("{carId}/{featureId}")]
        public async Task<ActionResult<CarFeature>> GetCarFeature(int carId, int featureId)
        {
            var carFeature = await _context.CarFeatures
                .FirstOrDefaultAsync(cf => cf.CarId == carId && cf.FeatureId == featureId);

            if (carFeature == null)
            {
                return NotFound();
            }

            return carFeature;
        }

        // POST: api/carfeatures
        [HttpPost]
        public async Task<ActionResult<CarFeature>> PostCarFeature(CarFeature carFeature)
        {
            _context.CarFeatures.Add(carFeature);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCarFeature", new { carId = carFeature.CarId, featureId = carFeature.FeatureId }, carFeature);
        }

        // POST: api/carfeatures/batch
        [HttpPost("batch")]
        public async Task<ActionResult<IEnumerable<CarFeature>>> PostCarFeatures(List<CarFeature> carFeatures)
        {
            if (carFeatures == null || !carFeatures.Any())
            {
                return BadRequest("No car features provided");
            }

            _context.CarFeatures.AddRange(carFeatures);
            await _context.SaveChangesAsync();

            return Ok(carFeatures);
        }

        // PUT: api/carfeatures/5/10
        [HttpPut("{carId}/{featureId}")]
        public async Task<IActionResult> PutCarFeature(int carId, int featureId, CarFeature carFeature)
        {
            if (carId != carFeature.CarId || featureId != carFeature.FeatureId)
            {
                return BadRequest();
            }

            _context.Entry(carFeature).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CarFeatureExists(carId, featureId))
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

        // DELETE: api/carfeatures/5/10
        [HttpDelete("{carId}/{featureId}")]
        public async Task<IActionResult> DeleteCarFeature(int carId, int featureId)
        {
            var carFeature = await _context.CarFeatures
                .FirstOrDefaultAsync(cf => cf.CarId == carId && cf.FeatureId == featureId);

            if (carFeature == null)
            {
                return NotFound();
            }

            _context.CarFeatures.Remove(carFeature);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/carfeatures/car/5
        [HttpDelete("car/{carId}")]
        public async Task<IActionResult> DeleteCarFeaturesByCar(int carId)
        {
            var carFeatures = await _context.CarFeatures
                .Where(cf => cf.CarId == carId)
                .ToListAsync();

            if (!carFeatures.Any())
            {
                return NotFound();
            }

            _context.CarFeatures.RemoveRange(carFeatures);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CarFeatureExists(int carId, int featureId)
        {
            return _context.CarFeatures.Any(e => e.CarId == carId && e.FeatureId == featureId);
        }
    }
}