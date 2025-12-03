using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Filme.Models
{
    public class Recenzie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int? ClientId { get; set; }   // nullable

        [Required]
        public int FilmId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string Comentariu { get; set; } = string.Empty;

        public DateTime DataRecenzie { get; set; } = DateTime.Now;

        [ForeignKey(nameof(ClientId))]
        public Client? Client { get; set; }

        [ForeignKey(nameof(FilmId))]
        public Film? Film { get; set; }
    }
}
