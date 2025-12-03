using Filme.Data;
using Filme.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Filme.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;   // Variabilă pentru accesul la baza de date

        public AuthController(AppDbContext context) //oferă automat acces la baza de date
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Client client)
        {
            // Aici avem nevoie de modelul Client complet (cu Nume, Rol etc.)
            if (await _context.Clienti.AnyAsync(u => u.Email == client.Email))
                return BadRequest("Email deja folosit!");



           
            _context.Clienti.Add(client);        //  Adauga noul obiect Client în contextul Entity Framework
            await _context.SaveChangesAsync();  // Salvăm modificările în baza de date 
            return Ok("Utilizator înregistrat cu succes!");
        }

        // MODIFICARE: Folosim 'LoginDto' în loc de 'Client' pentru a evita erorile de validare (lipsa numelui)
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginData)
        {
            if (string.IsNullOrEmpty(loginData.Email) || string.IsNullOrEmpty(loginData.Parola))
            {
                return BadRequest("Email și parola sunt obligatorii.");
            }

            var user = await _context.Clienti.FirstOrDefaultAsync(u =>
                u.Email == loginData.Email && u.Parola == loginData.Parola);

            if (user == null)   // Dacă variabila user este null, înseamnă că datele sunt greșite
                return Unauthorized("Email sau parolă incorectă!");

            // // "Claims" sunt informații pe care le "lipim" de utilizatorul logat pentru a le folosi ulterior (ex: să știm cum îl cheamă sau dacă e Admin)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Nume),
                new Claim(ClaimTypes.Role, user.Rol)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(    // are loc autentificarea efectivă.
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            // Returnăm datele utilizatorului pentru JavaScript
            return Ok(new
            {
                id = user.Id,
                nume = user.Nume,
                rol = user.Rol
            });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return Ok("Delogat cu succes!");
        }
    }

    // CLASA SPECIALA PENTRU LOGIN 
    // Aceasta nu cere "Nume", deci validarea va trece cu succes.
    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Parola { get; set; } = string.Empty;
    }
}