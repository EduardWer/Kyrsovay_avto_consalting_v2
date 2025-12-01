using Auto_shop_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Auto_shop_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdvertisementDetailsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdvertisementDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/AdvertisementDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AdvertisementDetail>>> GetAdvertisementDetails(
            [FromQuery] string? brand = null,
            [FromQuery] string? model = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] int? minYear = null,
            [FromQuery] int? maxYear = null,
            [FromQuery] string? transmission = null,
            [FromQuery] string? driveType = null)
        {
            var query = _context.AdvertisementDetails.AsQueryable();

            // Фильтры
            if (!string.IsNullOrEmpty(brand))
                query = query.Where(ad => ad.BrandName.Contains(brand));
            
            if (!string.IsNullOrEmpty(model))
                query = query.Where(ad => ad.ModelName.Contains(model));
            
            if (minPrice.HasValue)
                query = query.Where(ad => ad.Price >= minPrice.Value);
            
            if (maxPrice.HasValue)
                query = query.Where(ad => ad.Price <= maxPrice.Value);
            
            if (minYear.HasValue)
                query = query.Where(ad => ad.ManufactureYear >= minYear.Value);
            
            if (maxYear.HasValue)
                query = query.Where(ad => ad.ManufactureYear <= maxYear.Value);
            
            if (!string.IsNullOrEmpty(transmission))
                query = query.Where(ad => ad.Transmission == transmission);
            
            if (!string.IsNullOrEmpty(driveType))
                query = query.Where(ad => ad.DriveType == driveType);

            return await query
                .OrderByDescending(ad => ad.PublishedAt)
                .ToListAsync();
        }

        // GET: api/AdvertisementDetails/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AdvertisementDetail>> GetAdvertisementDetail(int id)
        {
            var advertisementDetail = await _context.AdvertisementDetails
                .FirstOrDefaultAsync(ad => ad.AdId == id);

            if (advertisementDetail == null)
            {
                return NotFound();
            }

            return advertisementDetail;
        }
    }
}