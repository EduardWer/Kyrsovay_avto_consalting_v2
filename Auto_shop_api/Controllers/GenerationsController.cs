using Auto_shop_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Auto_shop_api
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenerationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GenerationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/generations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Generation>>> GetGenerations()
        {
            return await _context.Generations.ToListAsync();
        }

        // GET: api/generations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Generation>> GetGeneration(int id)
        {
            var generation = await _context.Generations.FindAsync(id);

            if (generation == null)
            {
                return NotFound();
            }

            return generation;
        }

        // GET: api/generations/model/5
        [HttpGet("model/{modelId}")]
        public async Task<ActionResult<IEnumerable<Generation>>> GetGenerationsByModel(int modelId)
        {
            return await _context.Generations
                .Where(g => g.ModelId == modelId)
                .ToListAsync();
        }

        // POST: api/generations
        [HttpPost]
        public async Task<ActionResult<Generation>> PostGeneration(Generation generation)
        {
            _context.Generations.Add(generation);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetGeneration", new { id = generation.GenerationId }, generation);
        }

        // PUT: api/generations/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGeneration(int id, Generation generation)
        {
            if (id != generation.GenerationId)
            {
                return BadRequest();
            }

            _context.Entry(generation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GenerationExists(id))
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

        // DELETE: api/generations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGeneration(int id)
        {
            var generation = await _context.Generations.FindAsync(id);
            if (generation == null)
            {
                return NotFound();
            }

            _context.Generations.Remove(generation);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool GenerationExists(int id)
        {
            return _context.Generations.Any(e => e.GenerationId == id);
        }
    }
}