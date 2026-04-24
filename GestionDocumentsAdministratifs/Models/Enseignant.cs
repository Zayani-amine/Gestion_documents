using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GestionDocuments.Models
{
    public class Enseignant
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }   // FK → AspNetUsers
        public IdentityUser User { get; set; }

        [Required(ErrorMessage = "Le matricule est obligatoire")]
        [StringLength(20)]
        [Display(Name = "Matricule")]
        public string Matricule { get; set; }

        [Required(ErrorMessage = "Le département est obligatoire")]
        [StringLength(100)]
        [Display(Name = "Département")]
        public string Departement { get; set; }

        [Required(ErrorMessage = "Le grade est obligatoire")]
        [StringLength(50)]
        [Display(Name = "Grade")]
        public string Grade { get; set; }

        [Required]
        [Display(Name = "Nom")]
        public string Nom { get; set; }

        [Required]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; }

        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}