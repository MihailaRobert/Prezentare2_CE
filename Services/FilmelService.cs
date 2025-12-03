using Filme.Models;
using Filme.Repositories;

namespace Filme.Services
{
    public class FilmService
    {
        private readonly IFilmRepository _repo;

        public FilmService(IFilmRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Film> GetTopRated()
        {
            return _repo.GetAll().Where(f => f.Rating >= 8.0);
        }

        
    }
}