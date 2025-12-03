using Filme.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Filme.Repositories
{
    public interface IFilmRepository
    {
        IEnumerable<Film> GetAll();
        Film? GetById(int id);
        void Add(Film film);
        void Delete(int id);
        void Save();
    }
}