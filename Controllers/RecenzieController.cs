using Filme.Data;
using Filme.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Filme.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecenzieController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RecenzieController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/recenzie
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var recenzii = await _context.Recenzii
                .Include(r => r.Film)
                .Include(r => r.Client)
                .Select(r => new {
                    r.Id,
                    r.ClientId,
                    NumeClient = r.Client != null ? r.Client.Nume : "(anonim)",
                    r.FilmId,
                    TitluFilm = r.Film != null ? r.Film.Titlu : "(necunoscut)",
                    r.Rating,
                    r.Comentariu,
                    r.DataRecenzie
                })
                .AsNoTracking()
                .ToListAsync();
            return Ok(recenzii);
        }

        // CERINTA 2: Istoric propriu
        // GET: api/recenzie/client/{clientId}
        [HttpGet("client/{clientId}")]
        public async Task<IActionResult> GetByClient(int clientId)
        {
            var recenzii = await _context.Recenzii
                .Where(r => r.ClientId == clientId)
                .Select(r => new {
                    r.FilmId,
                    r.Rating,
                    r.Comentariu,
                    r.DataRecenzie
                })
                .AsNoTracking()
                .ToListAsync();
            return Ok(recenzii);
        }

        // POST: api/recenzie
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Recenzie recenzie)
        {
            if (recenzie == null || recenzie.Rating < 1 || recenzie.Rating > 5 || recenzie.ClientId <= 0 || recenzie.FilmId <= 0)
                return BadRequest("Date invalide (Rating 1-5, ClientId si FilmId obligatorii).");


            //Verificăm integritatea datelor(dacă Filmul și Clientul există fizic în DB)
            var film = await _context.Filme.FindAsync(recenzie.FilmId);
            var client = await _context.Clienti.FindAsync(recenzie.ClientId);

            if (film == null) return NotFound("Filmul nu există.");
            if (client == null) return NotFound("Clientul nu există.");

            // Verificam daca exista deja o recenzie de la acest client pentru acest film (update sau insert)
            var existing = await _context.Recenzii
                .FirstOrDefaultAsync(r => r.ClientId == recenzie.ClientId && r.FilmId == recenzie.FilmId);

            if (existing != null)
            {
                existing.Rating = recenzie.Rating;
                existing.Comentariu = recenzie.Comentariu;
                existing.DataRecenzie = DateTime.Now;
                _context.Recenzii.Update(existing);
            }
            else
            {//creăm o înregistrare nouă.
                recenzie.DataRecenzie = DateTime.Now;
                _context.Recenzii.Add(recenzie);
            }

            await _context.SaveChangesAsync();                   //Salvarea modificărilor în bază
            return Ok(new { mesaj = "Recenzie salvată!" });
        }

        [HttpDelete("{id}")]   // Șterge o recenzie după ID-ul ei
        public async Task<IActionResult> Delete(int id)
        {
            var recenzie = await _context.Recenzii.FindAsync(id);
            if (recenzie == null) return NotFound("Recenzia nu există.");
            _context.Recenzii.Remove(recenzie);
            await _context.SaveChangesAsync();
            return Ok(new { mesaj = "Ștearsă cu succes!" });
        }
    }
}