using Filme.Data;
using Filme.Models;
using Microsoft.EntityFrameworkCore;

namespace Filme.Repositories
{// Implementarea interfeței IClientRepository
 // Implementarea interfeței IClientRepository
    public class ClientRepository : IClientRepository
    {
        private readonly AppDbContext _context; // Contextul bazei de date
        // Constructor care primește contextul bazei de date
        public ClientRepository(AppDbContext context)
        {
            _context = context; // Inițializează contextul
        }
        // Metodă asincronă pentru a obține toți clienții
        public async Task<List<Client>> GetAllAsync()
        {
            // Întoarce o listă de clienți din baza de date
            return await _context.Clienti.ToListAsync();
        }
        // Metodă asincronă pentru a obține un client după ID
        public async Task<Client?> GetByIdAsync(int id)
        {
            // Caută un client după ID și returnează rezultatul (poate fi null)
            return await _context.Clienti.FindAsync(id);
        }
        // Metodă asincronă pentru a adăuga un nou client
        public async Task<Client> AddAsync(Client client)
        {
            // Adaugă clientul la contextul bazei de date
            _context.Clienti.Add(client);
            await _context.SaveChangesAsync(); // Salvează modificările în baza de date
            return client; // Întoarce clientul adăugat
        }
        // Metodă asincronă pentru a actualiza un client existent
        public async Task<bool> UpdateAsync(Client client)
        {
            // Setează starea entității ca modificată
            _context.Entry(client).State = EntityState.Modified;
            await _context.SaveChangesAsync(); // Salvează modificările în baza de date
            return true; 
        }
        // Metodă asincronă pentru a șterge un client după ID
        public async Task<bool> DeleteAsync(int id)
        {
            // Caută clientul după ID
            var client = await _context.Clienti.FindAsync(id);
            if (client == null) return false; // Returnează false dacă clientul nu există
            _context.Clienti.Remove(client); // Elimină clientul din context
            await _context.SaveChangesAsync(); // Salvează modificările în baza de date
            return true; 
        }
    }
}
