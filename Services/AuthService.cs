using Filme.Data;
using Filme.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Filme.Services
{// Serviciu pentru autentificare și înregistrare utilizatori
    public class AuthService
    {
        private readonly AppDbContext _context;// Contextul bazei de date

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task RegisterAsync(string email, string password, string nume, string telefon, string rol)
        {
            if (await _context.Clienti.AnyAsync(c => c.Email == email))
                throw new Exception("Email deja folosit.");

            var client = new Client
            {
                Email = email,
                Parola = HashPassword(password), //  folosește funcția corectă
                Nume = nume,
                Telefon = telefon,
                Rol = rol
            };

            _context.Clienti.Add(client);
            await _context.SaveChangesAsync();
        }

        public async Task<Client?> LoginAsync(string email, string password)
        {
            var client = await _context.Clienti.FirstOrDefaultAsync(c => c.Email == email);
            if (client == null) return null;

            var hashed = HashPassword(password); // criptează parola introdusă

            return client.Parola == hashed ? client : null;
        }

        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())// Creează o instanță SHA256
            {
                var bytes = Encoding.UTF8.GetBytes(password);// Calculează hash-ul pentru password
                var hash = sha256.ComputeHash(bytes);  // Calculează hash-ul pentru password
                return Convert.ToBase64String(hash); // Transformă hash-ul în string de tip base64
            }
        }
    }
}
