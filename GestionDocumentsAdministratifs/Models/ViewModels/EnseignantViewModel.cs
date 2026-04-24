using System.ComponentModel.DataAnnotations;

namespace GestionDocuments.Models.ViewModels
{
    public class EnseignantViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(200), Display(Name = "Nom")]
        public string Nom { get; set; }

        [Required, StringLength(200), Display(Name = "Prénom")]
        public string Prenom { get; set; }

        [Required, EmailAddress, Display(Name = "Email")]
        public string Email { get; set; }

        [Required, StringLength(20), Display(Name = "Matricule")]
        public string Matricule { get; set; }

        [Required, StringLength(100), Display(Name = "Département")]
        public string Departement { get; set; }

        [Required, StringLength(50), Display(Name = "Grade")]
        public string Grade { get; set; }

        // Mot de passe uniquement à la création
        [DataType(DataType.Password), Display(Name = "Mot de passe")]
        public string? MotDePasse { get; set; }
    }
}