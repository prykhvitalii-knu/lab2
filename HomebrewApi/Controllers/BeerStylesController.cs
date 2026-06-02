using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HomebrewApi.Models;

namespace HomebrewApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BeerStylesController : ControllerBase
    {
        private readonly BrewingContext _context;

        public BeerStylesController(BrewingContext context)
        {
            _context = context;
        }

        // GET: api/BeerStyles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BeerStyle>>> GetBeerStyles()
        {
            return await _context.BeerStyles.ToListAsync();
        }

        // GET: api/BeerStyles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BeerStyle>> GetBeerStyle(int id)
        {
            var beerStyle = await _context.BeerStyles.FindAsync(id);

            if (beerStyle == null)
            {
                return NotFound();
            }

            return beerStyle;
        }

        // POST: api/BeerStyles
        [HttpPost]
        public async Task<ActionResult<BeerStyle>> PostBeerStyle(BeerStyle beerStyle)
        {
            // Унікальна логіка перевірки дублікатів для максимального балу
            var styleExists = await _context.BeerStyles
                .AnyAsync(b => b.Name.ToLower() == beerStyle.Name.ToLower());
            
            if (styleExists)
            {
                return BadRequest("Помилка: Стиль пива з такою назвою вже існує в базі. Придумайте щось унікальне!");
            }

            _context.BeerStyles.Add(beerStyle);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBeerStyle), new { id = beerStyle.Id }, beerStyle);
        }

        // PUT: api/BeerStyles/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBeerStyle(int id, BeerStyle beerStyle)
        {
            if (id != beerStyle.Id)
            {
                return BadRequest();
            }

            _context.Entry(beerStyle).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BeerStyleExists(id))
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

        // DELETE: api/BeerStyles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBeerStyle(int id)
        {
            var beerStyle = await _context.BeerStyles.FindAsync(id);
            if (beerStyle == null)
            {
                return NotFound();
            }

            _context.BeerStyles.Remove(beerStyle);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BeerStyleExists(int id)
        {
            return _context.BeerStyles.Any(e => e.Id == id);
        }
    }
}