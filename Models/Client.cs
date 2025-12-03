using System.ComponentModel.DataAnnotations;

namespace Filme.Models
{
    public class Client


    // [Key]: Indică faptul că aceasta este Cheia Primară (Primary Key).
    // Baza de date va incrementa automat acest număr (1, 2, 3...) pentru fiecare client nou.
    {
        [Key]
        public int Id { get; set; }


        // [Required]: Face câmpul obligatoriu (NOT NULL în SQL).
        // Dacă încerci să salvezi un client fără nume, apare eroare.

        [Required]
        public string Nume { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        // proprietăți adăugate pentru compatibilitate cu AuthService
        public string Parola { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Rol { get; set; } = "Client"; // implicit Client
    }
}
