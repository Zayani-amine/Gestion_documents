using System.ComponentModel.DataAnnotations;

namespace GestionDocuments.Models
{
    public class HistoriqueDocument
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Action { get; set; }   // ex: "Dépôt", "Validation", "Refus"

        public DateTime Date { get; set; } = DateTime.Now;

        public string? Auteur { get; set; }  // email ou nom de l'acteur

        public int DocumentId { get; set; }
        public Document Document { get; set; }
    }
}