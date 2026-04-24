using System.ComponentModel.DataAnnotations;

namespace GestionDocuments.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Message { get; set; }

        public bool Lu { get; set; } = false;

        public DateTime DateEnvoi { get; set; } = DateTime.Now;

        // FK Destinataire
        public int EnseignantId { get; set; }
        public Enseignant Enseignant { get; set; }

        // FK Document concerné (optionnel)
        public int? DocumentId { get; set; }
        public Document? Document { get; set; }
    }
}