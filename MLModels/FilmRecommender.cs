using Filme.Data;
using Filme.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Filme.MLModels
{
    
    // Clasa responsabilă pentru recomandarea filmelor.
    // Poate recomanda pe baza unui film dat sau pe baza preferințelor unui utilizator.
    
    public class FilmRecommender
    {
        private readonly AppDbContext _context;


        // Constructorul primește acces la baza de date pentru a putea citi filmele și recenziile.
        public FilmRecommender(AppDbContext context)
        {
            _context = context;
        }

        
        // Recomandă un film similar cu un alt film, pe baza genurilor comune.
        
        public async Task<Film?> RecomandaPeBazaGenuluiAsync(int filmId)
        {
            var filmRef = await _context.Filme.FirstOrDefaultAsync(f => f.Id == filmId);  //Găsim filmul de referință (sursa)
            if (filmRef == null)
                return null;


            //Extragem genurile filmului sursă
            var genuriRef = filmRef.Gen
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(g => g.Trim().ToLower())
                .ToList();


            //Luăm toate CELELALTE filme din bază (excludem filmul sursă)
            var filme = await _context.Filme
                .Where(f => f.Id != filmRef.Id)
                .ToListAsync();

            Film? bestMatch = null;
            int maxMatch = 0;  // Numărul maxim de genuri comune găsite



            //Parcurgem fiecare film candidat și numărăm potrivirile
            foreach (var f in filme)
            {
                var genuri = f.Gen
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(g => g.Trim().ToLower())
                    .ToList();

                int matches = genuriRef.Count(g => genuri.Contains(g));
                if (matches > maxMatch)
                {
                    maxMatch = matches;
                    bestMatch = f;
                }
            }

            // Dacă nu s-a găsit niciun film cu gen comun, returnăm cel mai popular (rating mare)
            if (bestMatch == null)
            {
                bestMatch = await _context.Filme
                    .Where(f => f.Id != filmRef.Id)
                    .OrderByDescending(f => f.Rating)
                    .FirstOrDefaultAsync();
            }

            return bestMatch;
        }

        
        /// Recomandă un film pentru un utilizator, pe baza genurilor filmelor
        /// la care a dat rating maxim și care nu au fost încă recenzate de el.
        
        public async Task<Film?> RecomandaPentruUtilizatorAsync(int clientId)
        {
            //  Găsim ratingul maxim dat de utilizator
            var maxRating = await _context.Recenzii
                .Where(r => r.ClientId == clientId)
                .MaxAsync(r => (int?)r.Rating);

            if (maxRating == null)
                return null; // utilizatorul nu are recenzii

            //  Luăm filmele cu acel rating maxim
            var filmeTop = await _context.Recenzii
                .Include(r => r.Film)
                .Where(r => r.ClientId == clientId && r.Rating == maxRating)
                .Select(r => r.Film!)
                .ToListAsync();

            //  Extragem genurile distincte din acele filme
            var genuriPreferate = filmeTop
                .SelectMany(f => f.Gen.Split(',', StringSplitOptions.RemoveEmptyEntries))
                .Select(g => g.Trim().ToLower())
                .Distinct()
                .ToList();

            if (!genuriPreferate.Any())
                return null;

            //  Găsim filmele neverecenzate de utilizator
            var filmeNeverecenzate = await _context.Filme
                .Where(f => !_context.Recenzii
                    .Any(r => r.ClientId == clientId && r.FilmId == f.Id))
                .ToListAsync();

            //  Comparăm genurile pentru a găsi cele mai multe potriviri
            Film? bestMatch = null;
            int maxMatch = 0;

            foreach (var film in filmeNeverecenzate)
            {
                var genuriFilm = film.Gen
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(g => g.Trim().ToLower())
                    .ToList();

                int matchCount = genuriFilm.Count(g => genuriPreferate.Contains(g));
                if (matchCount > maxMatch)
                {
                    maxMatch = matchCount;
                    bestMatch = film;
                }
            }

            //  Dacă nu avem potriviri, alegem cel mai popular film (rating mare)
            if (bestMatch == null)
            {
                bestMatch = await _context.Filme
                    .Where(f => !_context.Recenzii
                        .Any(r => r.ClientId == clientId && r.FilmId == f.Id))
                    .OrderByDescending(f => f.Rating)
                    .FirstOrDefaultAsync();
            }

            return bestMatch;
        }
    }
}
