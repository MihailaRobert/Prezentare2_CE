using Filme.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Filme.Data


// Această clasă este "podul" dintre codul C# și baza de date (SQLite).
// Ea moștenește din 'DbContext', clasa principală din Entity Framework.
{





    // Constructorul care primește opțiunile de configurare (ex: Connection String)
    // Aceste opțiuni sunt trimise din Program.cs când pornește aplicația.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Film> Filme { get; set; }   // DB SETS (Tabelele Bazei de Date)
        public DbSet<Client> Clienti { get; set; }
        public DbSet<Recenzie> Recenzii { get; set; }
        public DbSet<User> Users { get; set; }



        //Această metodă este apelată pentru a configura baza de date dacă nu a fost setată deja.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "filme.db"); // Construim calea completă către fișierul bazei de date (filme.db)
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }
    }
}
