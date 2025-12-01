using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_shop_api.Models;

namespace Auto_shop_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchasesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PurchasesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/purchases
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Purchase>>> GetPurchases()
        {
            return await _context.Purchases.ToListAsync();
        }

        // GET: api/purchases/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Purchase>> GetPurchase(int id)
        {
            var purchase = await _context.Purchases.FindAsync(id);

            if (purchase == null)
            {
                return NotFound();
            }

            return purchase;
        }

        // GET: api/purchases/buyer/5
        [HttpGet("buyer/{buyerId}")]
        public async Task<ActionResult<IEnumerable<Purchase>>> GetPurchasesByBuyer(int buyerId)
        {
            return await _context.Purchases
                .Where(p => p.BuyerId == buyerId)
                .ToListAsync();
        }

        // GET: api/purchases/seller/5
        [HttpGet("seller/{sellerId}")]
        public async Task<ActionResult<IEnumerable<Purchase>>> GetPurchasesBySeller(int sellerId)
        {
            return await _context.Purchases
                .Where(p => p.SellerId == sellerId)
                .ToListAsync();
        }

        // POST: api/purchases
        [HttpPost]
        public async Task<ActionResult<Purchase>> PostPurchase(Purchase purchase)
        {
            // Проверяем, что автомобиль не продан
            var car = await _context.Cars.FindAsync(purchase.CarId);
            if (car != null && car.IsSold)
            {
                return BadRequest("Car is already sold");
            }

            // Помечаем автомобиль как проданный
            if (car != null)
            {
                car.IsSold = true;
            }

            // Деактивируем объявление, если оно есть
            var advertisement = await _context.Advertisements
                .FirstOrDefaultAsync(a => a.CarId == purchase.CarId);
            
            if (advertisement != null)
            {
                advertisement.IsActive = false;
            }

            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPurchase", new { id = purchase.PurchaseId }, purchase);
        }

        // PUT: api/purchases/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPurchase(int id, Purchase purchase)
        {
            if (id != purchase.PurchaseId)
            {
                return BadRequest();
            }

            _context.Entry(purchase).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PurchaseExists(id))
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

        // PATCH: api/purchases/5/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdatePurchaseStatus(int id, [FromBody] string status)
        {
            var purchase = await _context.Purchases.FindAsync(id);
            if (purchase == null)
            {
                return NotFound();
            }

            purchase.Status = status;

            // Если сделка отменена, возвращаем автомобиль в продажу
            if (status == "cancelled")
            {
                var car = await _context.Cars.FindAsync(purchase.CarId);
                if (car != null)
                {
                    car.IsSold = false;
                }

                // Активируем объявление, если оно есть
                var advertisement = await _context.Advertisements
                    .FirstOrDefaultAsync(a => a.CarId == purchase.CarId);
                
                if (advertisement != null)
                {
                    advertisement.IsActive = true;
                }
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/purchases/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePurchase(int id)
        {
            var purchase = await _context.Purchases.FindAsync(id);
            if (purchase == null)
            {
                return NotFound();
            }

            _context.Purchases.Remove(purchase);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PurchaseExists(int id)
        {
            return _context.Purchases.Any(e => e.PurchaseId == id);
        }
    }
}