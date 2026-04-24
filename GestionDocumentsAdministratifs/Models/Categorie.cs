using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace GestionDocuments.Models
{
    public class Categorie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100)]
        public string Nom { get; set; }

        public string? Description { get; set; }

        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}