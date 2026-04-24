using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using GestionDocuments.Models;

namespace GestionDocuments.Models.ViewModels
{
    public class DocumentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire")]
        public string Titre { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Veuillez sélectionner un type")]
        [Display(Name = "Type de document")]
        public int TypeDocumentId { get; set; }

        public IFormFile? Fichier { get; set; }

        public SelectList? TypesDocuments { get; set; }

        // Propriétés pour les filtres
        public string? Recherche { get; set; }
        public int? FiltreType { get; set; }
        public StatutDocument? FiltreStatut { get; set; }
        public SelectList? FiltreStatuts { get; set; }
    }
}