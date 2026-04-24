namespace GestionDocuments.Services
{
    public interface IFileService
    {
        Task<(string nomFichier, string nomOriginal, string type, long taille)>
            SauvegarderFichierAsync(IFormFile fichier);
        void SupprimerFichier(string nomFichier);
        string ObtenirCheminTelechargement(string nomFichier);
    }
}