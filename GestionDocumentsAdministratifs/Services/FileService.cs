namespace GestionDocuments.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private readonly string _dossierUploads;

        // Extensions autorisées
        private readonly string[] _extensionsAutorisees =
            { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".jpg", ".jpeg", ".png", ".txt" };

        public FileService(IWebHostEnvironment env)
        {
            _env = env ?? throw new ArgumentNullException(nameof(env));
            _dossierUploads = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(_dossierUploads);
        }

        public async Task<(string, string, string, long)> SauvegarderFichierAsync(IFormFile fichier)
        {
            if (fichier == null)
                throw new ArgumentNullException(nameof(fichier), "Le fichier est requis.");

            if (string.IsNullOrWhiteSpace(fichier.FileName))
                throw new InvalidOperationException("Le nom du fichier est invalide.");

            var extension = Path.GetExtension(fichier.FileName).ToLowerInvariant();

            if (string.IsNullOrEmpty(extension) || !_extensionsAutorisees.Contains(extension))
                throw new InvalidOperationException($"Extension '{extension}' non autorisée. Formats acceptés : {string.Join(", ", _extensionsAutorisees)}");

            if (fichier.Length == 0)
                throw new InvalidOperationException("Le fichier est vide.");

            if (fichier.Length > 10 * 1024 * 1024) // 10 Mo max
                throw new InvalidOperationException("Fichier trop volumineux (max 10 Mo).");

            var nomUnique = $"{Guid.NewGuid()}{extension}";
            var chemin = Path.Combine(_dossierUploads, nomUnique);

            await using var stream = new FileStream(chemin, FileMode.Create, FileAccess.Write, FileShare.None);
            await fichier.CopyToAsync(stream);
            await stream.FlushAsync();

            return (nomUnique, fichier.FileName, extension, fichier.Length);
        }

        public void SupprimerFichier(string nomFichier)
        {
            var chemin = Path.Combine(_dossierUploads, nomFichier);
            if (File.Exists(chemin)) File.Delete(chemin);
        }

        public string ObtenirCheminTelechargement(string nomFichier)
            => Path.Combine(_dossierUploads, nomFichier);
    }
}