using GestionDocuments.Models;
using GestionDocuments.Models.ViewModels;
using GestionDocuments.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionDocuments.Controllers
{
    [Authorize]
    public class DocumentController : Controller
    {
        private readonly IDocumentService _docService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DocumentController(IDocumentService docService,
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _docService = docService;
            _context = context;
            _userManager = userManager;
        }

        // ── Index : Admin voit tout, Enseignant voit les siens ──
        public async Task<IActionResult> Index(
            string? recherche, int? typeId, StatutDocument? statut)
        {
            var user = await _userManager.GetUserAsync(User);
            IEnumerable<Document> documents;

            if (User.IsInRole("Admin"))
            {
                documents = await _docService.GetTousAsync(recherche, typeId, statut);
            }
            else
            {
                var enseignant = await _context.Enseignants
                    .FirstOrDefaultAsync(e => e.UserId == user!.Id);
                if (enseignant == null) return RedirectToAction("Index", "Home");
                documents = await _docService.GetParEnseignantAsync(
                    enseignant.Id, recherche, typeId, statut);
            }

            var types = await _context.TypesDocuments.ToListAsync();
            var vm = new DocumentViewModel
            {
                Recherche = recherche,
                FiltreType = typeId,
                FiltreStatut = statut,
                TypesDocuments = new SelectList(types, "Id", "Libelle"),
                FiltreStatuts = new SelectList(
                    Enum.GetValues<StatutDocument>()
                        .Select(s => new { Value = (int)s, Text = s.ToString() }),
                    "Value", "Text")
            };

            ViewBag.Documents = documents;
            return View(vm);
        }

        // ── Détails ──────────────────────────────────────────────
        public async Task<IActionResult> Details(int id)
        {
            var doc = await _docService.GetParIdAsync(id);
            if (doc == null) return NotFound();
            return View(doc);
        }

        // ── Créer (Enseignant seulement) ─────────────────────────
        [Authorize(Roles = "Enseignant")]
        public async Task<IActionResult> Create()
        {
            var vm = new DocumentViewModel
            {
                TypesDocuments = new SelectList(
                    await _context.TypesDocuments.ToListAsync(), "Id", "Libelle")
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Enseignant")]
        public async Task<IActionResult> Create(DocumentViewModel vm)
        {
            // Validation du fichier
            if (vm.Fichier == null || vm.Fichier.Length == 0)
                ModelState.AddModelError("Fichier", "Veuillez sélectionner un fichier valide.");
            else if (vm.Fichier.Length > 10 * 1024 * 1024)
                ModelState.AddModelError("Fichier", "Le fichier ne doit pas dépasser 10 Mo.");

            if (!ModelState.IsValid)
            {
                vm.TypesDocuments = new SelectList(
                    await _context.TypesDocuments.ToListAsync(), "Id", "Libelle");
                return View(vm);
            }

            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    throw new Exception("Utilisateur non connecté.");

                var enseignant = await _context.Enseignants
                    .FirstOrDefaultAsync(e => e.UserId == user.Id)
                    ?? throw new Exception("Profil enseignant introuvable.");

                var doc = new Document
                {
                    Titre = vm.Titre ?? throw new Exception("Le titre est requis."),
                    Description = vm.Description,
                    TypeDocumentId = vm.TypeDocumentId,
                    EnseignantId = enseignant.Id
                };

                await _docService.CreerAsync(doc, vm.Fichier!);
                TempData["Succes"] = "Document déposé avec succès. En attente de validation.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erreur lors du dépôt : {ex.Message}");
                vm.TypesDocuments = new SelectList(
                    await _context.TypesDocuments.ToListAsync(), "Id", "Libelle");
                return View(vm);
            }
        }

        // ── Télécharger ──────────────────────────────────────────
        public async Task<IActionResult> Telecharger(int id)
        {
            var (contenu, type, nom) = await _docService.TelechargementAsync(id);
            return File(contenu, type, nom);
        }

        // ── Supprimer (soft delete, Enseignant = ses docs) ───────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Supprimer(int id)
        {
            await _docService.SupprimerAsync(id);
            TempData["Succes"] = "Document supprimé.";
            return RedirectToAction(nameof(Index));
        }

        // ── Valider (Admin) ──────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Valider(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            await _docService.ValiderAsync(id, user!.Email!);
            TempData["Succes"] = "Document validé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        // ── GET Refuser (Admin) ──────────────────────────────────
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Refuser(int id)
        {
            var doc = await _docService.GetParIdAsync(id);
            if (doc == null) return NotFound();

            var vm = new ValiderDocumentViewModel
            {
                DocumentId = doc.Id,
                TitreDocument = doc.Titre,
                EnseignantNom = $"{doc.Enseignant.Nom} {doc.Enseignant.Prenom}"
            };
            return View(vm);
        }

        // ── POST Refuser (Admin) ─────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Refuser(ValiderDocumentViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.MotifRefus))
                ModelState.AddModelError("MotifRefus", "Le motif est obligatoire.");

            if (!ModelState.IsValid) return View(vm);

            var user = await _userManager.GetUserAsync(User);
            await _docService.RefuserAsync(vm.DocumentId, vm.MotifRefus!, user!.Email!);
            TempData["Succes"] = "Document refusé.";
            return RedirectToAction(nameof(Index));
        }
    }
}