using Auto_shop_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Auto_shop_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarFullDetailsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CarFullDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/CarFullDetails/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CarFullDetail>> GetCarFullDetail(int id)
        {
            var carFullDetail = await _context.CarFullDetails
                .FirstOrDefaultAsync(c => c.CarId == id);

            if (carFullDetail == null)
            {
                return NotFound();
            }

            return carFullDetail;
        }

        // GET: api/CarFullDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarFullDetail>>> GetCarFullDetails(
            [FromQuery] int? brandId = null,
            [FromQuery] int? modelId = null)
        {
            var query = _context.CarFullDetails.AsQueryable();

            if (brandId.HasValue)
                query = query.Where(c => c.BrandId == brandId.Value);
            
            if (modelId.HasValue)
                query = query.Where(c => c.ModelId == modelId.Value);

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }
    }
}