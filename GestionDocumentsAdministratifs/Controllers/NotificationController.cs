using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionDocuments.Models;

namespace GestionDocuments.Controllers
{
    [Authorize(Roles = "Enseignant")]
    public class NotificationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public NotificationController(ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var ens = await _context.Enseignants
                .FirstOrDefaultAsync(e => e.UserId == user!.Id);
            if (ens == null) return RedirectToAction("Index", "Document");

            var notifs = await _context.Notifications
                .Where(n => n.EnseignantId == ens.Id)
                .OrderByDescending(n => n.DateEnvoi)
                .ToListAsync();

            // Marquer toutes comme lues
            foreach (var n in notifs.Where(n => !n.Lu))
                n.Lu = true;
            await _context.SaveChangesAsync();

            return View(notifs);
        }
    }
}