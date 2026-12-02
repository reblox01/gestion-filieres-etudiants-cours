using DESKTOP_KYCGNOQA.Data;
using DESKTOP_KYCGNOQA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_KYCGNOQA.Controllers
{
    public class FilieresController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<FilieresController> _logger;

        public FilieresController(AppDbContext context, ILogger<FilieresController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Filieres
        public async Task<IActionResult> Index()
        {
            try
            {
                var liste = await _context.Filieres
                    .Include(f => f.Etudiants)
                    .Include(f => f.Cours)
                    .AsNoTracking()
                    .OrderBy(f => f.Nom)
                    .ToListAsync();

                return View(liste);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement de la liste des filieres impossible.");
                TempData["Erreur"] = "Impossible de charger les filieres.";
                return View(new List<Filiere>());
            }
        }

        // GET: /Filieres/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var filiere = await _context.Filieres
                    .Include(f => f.Etudiants)
                    .Include(f => f.Cours)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (filiere == null) return NotFound();

                return View(filiere);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Detail de la filiere {Id} introuvable.", id);
                TempData["Erreur"] = "Impossible d'afficher cette filiere.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Filieres/Create
        public IActionResult Create()
        {
            try
            {
                return View(new Filiere());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du formulaire d'ajout d'une filiere impossible.");
                TempData["Erreur"] = "Impossible d'ouvrir le formulaire.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Filieres/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Code,Nom,Description")] Filiere filiere)
        {
            if (!ModelState.IsValid) return View(filiere);

            try
            {
                _context.Add(filiere);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Filiere ajoutee avec succes.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Insertion de la filiere {Code} refusee.", filiere.Code);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce code existe deja.");
                return View(filiere);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue a l'ajout d'une filiere.");
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                return View(filiere);
            }
        }

        // GET: /Filieres/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var filiere = await _context.Filieres.FindAsync(id);
                if (filiere == null) return NotFound();

                return View(filiere);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement de la filiere {Id} pour modification impossible.", id);
                TempData["Erreur"] = "Impossible de modifier cette filiere.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Filieres/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Nom,Description")] Filiere modele)
        {
            if (id != modele.Id) return NotFound();
            if (!ModelState.IsValid) return View(modele);

            try
            {
                var existante = await _context.Filieres.FindAsync(id);
                if (existante == null) return NotFound();

                existante.Code = modele.Code;
                existante.Nom = modele.Nom;
                existante.Description = modele.Description;

                await _context.SaveChangesAsync();

                TempData["Succes"] = "Filiere modifiee avec succes.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Conflit de concurrence sur la filiere {Id}.", id);
                ModelState.AddModelError(string.Empty, "L'enregistrement a ete modifie entre-temps. Rechargez la page.");
                return View(modele);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Mise a jour de la filiere {Id} refusee.", id);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce code est deja utilise.");
                return View(modele);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue a la modification de la filiere {Id}.", id);
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                return View(modele);
            }
        }

        // GET: /Filieres/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var filiere = await _context.Filieres
                    .Include(f => f.Etudiants)
                    .Include(f => f.Cours)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (filiere == null) return NotFound();

                return View(filiere);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement de la filiere {Id} pour suppression impossible.", id);
                TempData["Erreur"] = "Impossible de supprimer cette filiere.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Filieres/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var filiere = await _context.Filieres
                    .Include(f => f.Etudiants)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (filiere == null) return NotFound();

                // Regle metier : on ne supprime pas une filiere qui contient des etudiants
                if (filiere.Etudiants.Any())
                {
                    TempData["Erreur"] = "Suppression refusee : cette filiere contient des etudiants.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Filieres.Remove(filiere);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Filiere supprimee.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Suppression de la filiere {Id} refusee par la base.", id);
                TempData["Erreur"] = "Suppression impossible : cet enregistrement est reference.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue a la suppression de la filiere {Id}.", id);
                TempData["Erreur"] = "Une erreur inattendue est survenue.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
