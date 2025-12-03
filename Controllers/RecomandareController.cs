using Filme.Data;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Filme.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecomandareController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RecomandareController(AppDbContext context)
        {
            _context = context;
        }



        // Calculează un scor total pentru fiecare gen de film
        // bazat pe rating-urile acumulate de filmele din acel gen.
        [HttpGet("genuri")]
        public IActionResult GetRecomandariPeGenuri()
        {
            var genRating = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase); //Inițializăm un Dicționar pentru a stoca perechi: "Nume Gen" -> "Scor Total"

            //Extragem din baza de date doar filmele care au fost notate (Rating > 0)
            var filme = _context.Filme
                .Where(f => f.Rating != null && f.Rating > 0)
                .ToList();

            foreach (var film in filme) //Procesăm fiecare film
            {
                if (string.IsNullOrWhiteSpace(film.Gen))  // Dacă filmul nu are genul completat, îl sărim
                    continue;


                //Spargem șirul de genuri
                var genuri = film.Gen
                    .Split(',', StringSplitOptions.RemoveEmptyEntries) //Elimină spațiile goale accidentale
                    .Select(g => g.Trim());

                foreach (var gen in genuri)  //Adăugăm rating-ul filmului la fiecare gen din care face parte
                {
                    if (!genRating.ContainsKey(gen))   //// Dacă genul nu există încă în dicționar, îl inițializăm cu 0
                        if (!genRating.ContainsKey(gen))
                            genRating[gen] = 0;

                    // Adunăm ratingul filmului la totalul acelui gen.
                    // Folosim (film.Rating ?? 0) pentru a trata cazul în care Rating este null (deși am filtrat mai sus, e good practice).
                    genRating[gen] += (film.Rating ?? 0);
                }
            }



            // Pregătim rezultatul final
            // Ordonăm genurile descrescător după scorul total (cele mai populare primele)
            var rezultat = genRating
                .OrderByDescending(g => g.Value)
                .Select(g => new { Gen = g.Key, TotalRating = Math.Round(g.Value, 1) })
                .ToList();

            return Ok(rezultat);
        }
    }
}