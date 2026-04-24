using GestionDocuments.Models;

namespace GestionDocuments.Services
{
    public interface IDocumentService
    {
        Task<IEnumerable<Document>> GetTousAsync(string? recherche, int? typeId, StatutDocument? statut);
        Task<IEnumerable<Document>> GetParEnseignantAsync(int enseignantId, string? recherche, int? typeId, StatutDocument? statut);
        Task<Document?> GetParIdAsync(int id);
        Task<Document> CreerAsync(Document document, IFormFile fichier);
        Task ValiderAsync(int id, string adminEmail);
        Task RefuserAsync(int id, string motif, string adminEmail);
        Task SupprimerAsync(int id);
        Task<(byte[] contenu, string type, string nom)> TelechargementAsync(int id);
    }
}