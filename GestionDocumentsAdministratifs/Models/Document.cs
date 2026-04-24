using System.ComponentModel.DataAnnotations;

namespace GestionDocuments.Models
{
    public enum StatutDocument { EnAttente, Valide, Refuse }

    public class Document
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire")]
        [StringLength(200)]
        [Display(Name = "Titre")]
        public string Titre { get; set; }

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required]
        public string NomFichier { get; set; }

        [Required]
        public string NomFichierOriginal { get; set; }

        public string TypeFichier { get; set; }

        public long TailleFichier { get; set; }

        public DateTime DateDepot { get; set; } = DateTime.Now;

        public DateTime? DateTraitement { get; set; }

        // Statut workflow
        [Display(Name = "Statut")]
        public StatutDocument Statut { get; set; } = StatutDocument.EnAttente;

        [StringLength(500)]
        [Display(Name = "Motif de refus")]
        public string? MotifRefus { get; set; }

        // FK Enseignant déposant
        [Required]
        public int EnseignantId { get; set; }
        public Enseignant Enseignant { get; set; }

        // FK TypeDocument
        [Required]
        public int TypeDocumentId { get; set; }
        public TypeDocument TypeDocument { get; set; }

        // Soft delete
        public bool EstArchive { get; set; } = false;

        public ICollection<HistoriqueDocument> Historiques { get; set; } = new List<HistoriqueDocument>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}