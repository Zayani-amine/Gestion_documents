using GestionDocuments.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionDocuments.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TypeDocumentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TypeDocumentController(ApplicationDbContext context)
            => _context = context;

        public async Task<IActionResult> Index()
            => View(await _context.TypesDocuments.ToListAsync());

        public IActionResult Create() => View(new TypeDocument());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TypeDocument vm)
        {
            if (!ModelState.IsValid) return View(vm);
            _context.TypesDocuments.Add(vm);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Type ajouté.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var t = await _context.TypesDocuments.FindAsync(id);
            if (t == null) return NotFound();
            return View(t);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TypeDocument vm)
        {
            if (!ModelState.IsValid) return View(vm);
            _context.TypesDocuments.Update(vm);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Type modifié.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var t = await _context.TypesDocuments.FindAsync(id);
            if (t != null)
            {
                _context.TypesDocuments.Remove(t);
                await _context.SaveChangesAsync();
            }
            TempData["Succes"] = "Type supprimé.";
            return RedirectToAction(nameof(Index));
        }
    }
}
