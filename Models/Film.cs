using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Filme.Models
{
    public class Film
    {
        [Key]
        public int Id { get; set; }

        public string Titlu { get; set; } = string.Empty;

        public string Gen { get; set; } = string.Empty;

        public decimal Pret { get; set; }

        public int AnLansare { get; set; }
        public string Regizor { get; set; } = string.Empty;
        public string Descriere { get; set; } = string.Empty;

        // Semnul întrebării (?) face variabila nullable. 
        // Asta permite verificarea (Rating ?? 0).
        public double? Rating { get; set; }

        [JsonIgnore]
        public ICollection<Recenzie>? Recenzii { get; set; }
    }
}