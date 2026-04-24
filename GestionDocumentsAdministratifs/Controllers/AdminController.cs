using GestionDocuments.Models;
using GestionDocuments.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionDocuments.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public AdminController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // ── Liste enseignants ─────────────────────────────────
        public async Task<IActionResult> Enseignants()
        {
            var liste = await _context.Enseignants.Include(e => e.User).ToListAsync();
            return View(liste);
        }

        // ── Ajouter enseignant ────────────────────────────────
        public IActionResult AjouterEnseignant() => View(new EnseignantViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterEnseignant(EnseignantViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            // Créer compte Identity
            var user = new IdentityUser
            {
                UserName = vm.Email,
                Email = vm.Email
            };
            var result = await _userManager.CreateAsync(user, vm.MotDePasse ?? "Enseignant123!");

            if (!result.Succeeded)
            {
                foreach (var e in result.Errors)
                    ModelState.AddModelError("", e.Description);
                return View(vm);
            }

            await _userManager.AddToRoleAsync(user, "Enseignant");

            // Créer profil Enseignant
            _context.Enseignants.Add(new Enseignant
            {
                UserId = user.Id,
                Nom = vm.Nom,
                Prenom = vm.Prenom,
                Matricule = vm.Matricule,
                Departement = vm.Departement,
                Grade = vm.Grade
            });
            await _context.SaveChangesAsync();

            TempData["Succes"] = "Enseignant ajouté.";
            return RedirectToAction(nameof(Enseignants));
        }

        // ── Modifier enseignant ───────────────────────────────
        public async Task<IActionResult> ModifierEnseignant(int id)
        {
            var e = await _context.Enseignants.Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (e == null) return NotFound();

            var vm = new EnseignantViewModel
            {
                Id = e.Id,
                Nom = e.Nom,
                Prenom = e.Prenom,
                Email = e.User.Email!,
                Matricule = e.Matricule,
                Departement = e.Departement,
                Grade = e.Grade
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ModifierEnseignant(EnseignantViewModel vm)
        {
            ModelState.Remove("MotDePasse");
            if (!ModelState.IsValid) return View(vm);

            var ens = await _context.Enseignants.FindAsync(vm.Id);
            if (ens == null) return NotFound();

            ens.Nom = vm.Nom;
            ens.Prenom = vm.Prenom;
            ens.Matricule = vm.Matricule;
            ens.Departement = vm.Departement;
            ens.Grade = vm.Grade;

            await _context.SaveChangesAsync();
            TempData["Succes"] = "Enseignant modifié.";
            return RedirectToAction(nameof(Enseignants));
        }

        // ── Supprimer enseignant ──────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerEnseignant(int id)
        {
            var ens = await _context.Enseignants.Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (ens == null) return NotFound();

            await _userManager.DeleteAsync(ens.User);
            _context.Enseignants.Remove(ens);
            await _context.SaveChangesAsync();

            TempData["Succes"] = "Enseignant supprimé.";
            return RedirectToAction(nameof(Enseignants));
        }
    }
}