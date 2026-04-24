using System.ComponentModel.DataAnnotations;

namespace GestionDocuments.Models.ViewModels
{
    public class ValiderDocumentViewModel
    {
        public int DocumentId { get; set; }
        public string TitreDocument { get; set; }
        public string EnseignantNom { get; set; }

        [Display(Name = "Motif de refus")]
        [StringLength(500)]
        public string? MotifRefus { get; set; }
    }
}