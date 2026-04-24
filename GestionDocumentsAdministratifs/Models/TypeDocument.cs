using System.ComponentModel.DataAnnotations;

namespace GestionDocuments.Models
{
    public class TypeDocument
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le libellé est obligatoire")]
        [StringLength(100)]
        [Display(Name = "Libellé")]
        public string Libelle { get; set; }

        [Display(Name = "Description")]
        public string? Description { get; set; }

        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}