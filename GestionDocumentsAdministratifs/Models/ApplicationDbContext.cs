using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionDocuments.Models
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Enseignant> Enseignants { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<TypeDocument> TypesDocuments { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<HistoriqueDocument> Historiques { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed TypeDocument
            builder.Entity<TypeDocument>().HasData(
                new TypeDocument { Id = 1, Libelle = "Attestation de travail", Description = "Document officiel d'emploi" },
                new TypeDocument { Id = 2, Libelle = "Fiche de paie", Description = "Bulletin de salaire mensuel" },
                new TypeDocument { Id = 3, Libelle = "Demande de congé", Description = "Formulaire de demande de congé" },
                new TypeDocument { Id = 4, Libelle = "Rapport d'activité", Description = "Rapport périodique d'activité" },
                new TypeDocument { Id = 5, Libelle = "Diplôme / Certificat", Description = "Justificatif de formation" }
            );
        }
    }
}