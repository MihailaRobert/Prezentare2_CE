using Filme.Data;
using Filme.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Filme.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    // Constructorul primește un context de aplicație (AppDbContext) pentru a interacționa cu baza de date.
    public class ClientController : ControllerBase
    {
        private readonly AppDbContext _context;  // Inițializare contextului pentru acces la date.

        public ClientController(AppDbContext context)
        {
            _context = context;
        }



        //  Returnează toți clienții
        [HttpGet]
        public async Task<IActionResult> GetAll() //Obține lista tuturor clienților
        {
            var clienti = await _context.Clienti.ToListAsync();   // Obținem toți clienții din baza de date
            return Ok(clienti);
        }

        //  Înregistrare client nou
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Client client)
        {
            // Email unic -Verificăm dacă există deja un cont cu acest email
            if (await _context.Clienti.AnyAsync(c => c.Email == client.Email))
                return BadRequest("Există deja un cont cu acest email.");

            //  Validare rol clientului
            var roluriValide = new[] { "Client", "Angajat", "Admin" };

            if (string.IsNullOrWhiteSpace(client.Rol))
                client.Rol = "Client";  // Dacă nu este specificat un rol, setăm un rol implicit de Client.


            // Validăm rolul oferit
            if (!roluriValide.Contains(client.Rol))
                return BadRequest("Rol invalid! Rolurile permise sunt: Client, Angajat, Admin.");

            

            // Salvare în DB
            _context.Clienti.Add(client);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                id = client.Id,
                nume = client.Nume,
                email = client.Email,
                rol = client.Rol
            });
        }

        //  Autentificare client existent
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            if (login == null || string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrWhiteSpace(login.Parola)) // Verificăm dacă datele de autentificare sunt valabile
                return BadRequest("Email sau parolă lipsă.");


            // Căutăm clientul în baza de date folosind email-ul și parola.
            var client = await _context.Clienti
                .FirstOrDefaultAsync(c =>
                    c.Email.ToLower() == login.Email.ToLower() &&
                    c.Parola == login.Parola);

            // Dacă clientul nu există, returnăm un mesaj de eroare.
            if (client == null)
            {
                return Unauthorized(new
                {
                    mesaj = "Email sau parola incorecte.",
                    email_primit = login.Email,
                    parola_primita = login.Parola
                });
            }

            return Ok(new
            {
                id = client.Id,
                nume = client.Nume,
                email = client.Email,
                rol = client.Rol
            });
        }
    }
}
