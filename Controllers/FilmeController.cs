using Filme.Data;
using Filme.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Filme.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FilmeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Filme
        // Modificat: Acum acceptă și clientId pentru a returna Rating-ul SPECIFIC al utilizatorului
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Film>>> GetFilme(string? gen = null, int? clientId = null)
        {
            // 1. Încărcăm filmele ÎMPREUNĂ cu recenziile lor
            var query = _context.Filme.Include(f => f.Recenzii).AsQueryable();

            if (!string.IsNullOrEmpty(gen))  //Filtrare după Gen
            {
                query = query.Where(f => f.Gen.ToLower().Contains(gen.ToLower()));
            }

            var filme = await query.ToListAsync();  //interogarea și aducem datele în memorie

            // Procesăm Rating-ul
            foreach (var film in filme)
            {
                // Resetăm ratingul la 0 ca punct de plecare
                film.Rating = 0;

                if (clientId.HasValue && film.Recenzii != null)
                {
                    // CERINTA TA: Căutăm DOAR recenzia dată de acest client
                    var recenzieClient = film.Recenzii
                        .FirstOrDefault(r => r.ClientId == clientId.Value);

                    if (recenzieClient != null)
                    {
                        // Dacă clientul a dat o notă, o afișăm pe aceea (fără calcule, fără medii)
                        film.Rating = recenzieClient.Rating;
                    }
                }
            }

            return Ok(filme);
        }

        // GET: api/Filme/coloane
        [HttpGet("coloane")]
        public IActionResult GetColoane()
        {
            var properties = typeof(Film).GetProperties()
                .Where(p => p.Name != "Recenzii")
                .Select(p => p.Name)
                .ToList();
            return Ok(properties);
        }

        // GET: api/Filme/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Film>> GetFilm(int id)
        {
            var film = await _context.Filme.FindAsync(id);
            if (film == null) return NotFound();
            return film;
        }

        // POST: api/Filme
        [HttpPost]
        public async Task<ActionResult<Film>> PostFilm(Film film)
        {
            _context.Filme.Add(film);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetFilm", new { id = film.Id }, film);
        }

        // PUT: api/Filme/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFilm(int id, Film film)
        {
            if (id != film.Id) return BadRequest();
            _context.Entry(film).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!FilmExists(id)) return NotFound(); else throw; }
            return NoContent();
        }

        // DELETE: api/Filme/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFilm(int id)
        {
            var film = await _context.Filme.FindAsync(id);
            if (film == null) return NotFound();
            _context.Filme.Remove(film);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool FilmExists(int id)
        {
            return _context.Filme.Any(e => e.Id == id);
        }
    }
}