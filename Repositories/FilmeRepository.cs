using Filme.Models;
using Filme.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Filme.Repositories
{
    public class FilmRepository : IFilmRepository  // Gestionează accesul la date specific pentru tabela 'Filme'.
    {
        private readonly AppDbContext _context;
        public FilmRepository(AppDbContext context) => _context = context;  // Primește contextul bazei de date.

        public IEnumerable<Film> GetAll() => _context.Filme.ToList();
        public Film? GetById(int id) => _context.Filme.Find(id);
        public void Add(Film film) => _context.Filme.Add(film);
        public void Delete(int id)
        {
            var film = _context.Filme.Find(id);
            if (film != null) _context.Filme.Remove(film);
        }
        public void Save() => _context.SaveChanges();
    }
}