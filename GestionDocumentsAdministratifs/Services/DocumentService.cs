using GestionDocuments.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionDocuments.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public DocumentService(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        // Liste admin (tous)
        public async Task<IEnumerable<Document>> GetTousAsync(
            string? recherche, int? typeId, StatutDocument? statut)
        {
            var query = _context.Documents
                .Include(d => d.TypeDocument)
                .Include(d => d.Enseignant)
                .Where(d => !d.EstArchive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(recherche))
                query = query.Where(d =>
                    d.Titre.Contains(recherche) ||
                    d.Enseignant.Nom.Contains(recherche) ||
                    d.Enseignant.Matricule.Contains(recherche));

            if (typeId.HasValue)
                query = query.Where(d => d.TypeDocumentId == typeId);

            if (statut.HasValue)
                query = query.Where(d => d.Statut == statut);

            return await query.OrderByDescending(d => d.DateDepot).ToListAsync();
        }

        // Liste enseignant (ses propres docs)
        public async Task<IEnumerable<Document>> GetParEnseignantAsync(
            int enseignantId, string? recherche, int? typeId, StatutDocument? statut)
        {
            var query = _context.Documents
                .Include(d => d.TypeDocument)
                .Where(d => d.EnseignantId == enseignantId && !d.EstArchive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(recherche))
                query = query.Where(d => d.Titre.Contains(recherche));

            if (typeId.HasValue)
                query = query.Where(d => d.TypeDocumentId == typeId);

            if (statut.HasValue)
                query = query.Where(d => d.Statut == statut);

            return await query.OrderByDescending(d => d.DateDepot).ToListAsync();
        }

        public async Task<Document?> GetParIdAsync(int id)
            => await _context.Documents
                .Include(d => d.TypeDocument)
                .Include(d => d.Enseignant)
                .Include(d => d.Historiques)
                .FirstOrDefaultAsync(d => d.Id == id);

        public async Task<Document> CreerAsync(Document document, IFormFile fichier)
        {
            if (fichier == null)
                throw new ArgumentException("Le fichier est requis.", nameof(fichier));

            var (nomFichier, nomOriginal, type, taille) =
                await _fileService.SauvegarderFichierAsync(fichier);

            document.NomFichier = nomFichier;
            document.NomFichierOriginal = nomOriginal;
            document.TypeFichier = type;
            document.TailleFichier = taille;
            document.DateDepot = DateTime.Now;
            document.Statut = StatutDocument.EnAttente;

            _context.Documents.Add(document);

            // Sauvegarder d'abord pour obtenir l'Id du document
            await _context.SaveChangesAsync();

            // Ajouter l'historique APRÈS avoir sauvegardé le document
            var auteur = document.Enseignant != null
                ? $"{document.Enseignant.Nom} {document.Enseignant.Prenom}"
                : "Enseignant";

            _context.Historiques.Add(new HistoriqueDocument
            {
                Action = "Dépôt du document",
                Date = DateTime.Now,
                Auteur = auteur.Trim(),
                DocumentId = document.Id
            });

            await _context.SaveChangesAsync();

            return document;
        }

        public async Task ValiderAsync(int id, string adminEmail)
        {
            var doc = await _context.Documents
                .Include(d => d.Enseignant)
                .FirstOrDefaultAsync(d => d.Id == id)
                ?? throw new Exception("Document introuvable.");

            doc.Statut = StatutDocument.Valide;
            doc.DateTraitement = DateTime.Now;

            _context.Historiques.Add(new HistoriqueDocument
            {
                Action = "Document validé",
                Date = DateTime.Now,
                Auteur = adminEmail,
                DocumentId = doc.Id
            });

            _context.Notifications.Add(new Notification
            {
                Message = $"Votre document « {doc.Titre} » a été validé.",
                EnseignantId = doc.EnseignantId,
                DocumentId = doc.Id,
                DateEnvoi = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }

        public async Task RefuserAsync(int id, string motif, string adminEmail)
        {
            var doc = await _context.Documents
                .Include(d => d.Enseignant)
                .FirstOrDefaultAsync(d => d.Id == id)
                ?? throw new Exception("Document introuvable.");

            doc.Statut = StatutDocument.Refuse;
            doc.MotifRefus = motif;
            doc.DateTraitement = DateTime.Now;

            _context.Historiques.Add(new HistoriqueDocument
            {
                Action = $"Document refusé — Motif : {motif}",
                Date = DateTime.Now,
                Auteur = adminEmail,
                DocumentId = doc.Id
            });

            _context.Notifications.Add(new Notification
            {
                Message = $"Votre document « {doc.Titre} » a été refusé. Motif : {motif}",
                EnseignantId = doc.EnseignantId,
                DocumentId = doc.Id,
                DateEnvoi = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }

        public async Task SupprimerAsync(int id)
        {
            var doc = await _context.Documents.FindAsync(id)
                ?? throw new Exception("Document introuvable.");
            doc.EstArchive = true;
            await _context.SaveChangesAsync();
        }

        public async Task<(byte[] contenu, string type, string nom)> TelechargementAsync(int id)
        {
            var doc = await GetParIdAsync(id)
                ?? throw new Exception("Document introuvable.");

            var chemin = _fileService.ObtenirCheminTelechargement(doc.NomFichier);
            var contenu = await File.ReadAllBytesAsync(chemin);

            var mimeType = doc.TypeFichier switch
            {
                ".pdf" => "application/pdf",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".jpg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            return (contenu, mimeType, doc.NomFichierOriginal);
        }
    }
}