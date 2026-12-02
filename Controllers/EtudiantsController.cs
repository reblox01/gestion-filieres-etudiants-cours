using DESKTOP_KYCGNOQA.Data;
using DESKTOP_KYCGNOQA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_KYCGNOQA.Controllers
{
    public class EtudiantsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<EtudiantsController> _logger;

        public EtudiantsController(AppDbContext context, ILogger<EtudiantsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Etudiants
        public async Task<IActionResult> Index()
        {
            try
            {
                var liste = await _context.Etudiants
                    .Include(e => e.Filiere)
                    .AsNoTracking()
                    .OrderBy(e => e.Nom).ThenBy(e => e.Prenom)
                    .ToListAsync();

                return View(liste);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement de la liste des etudiants impossible.");
                TempData["Erreur"] = "Impossible de charger les etudiants.";
                return View(new List<Etudiant>());
            }
        }

        // GET: /Etudiants/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var etudiant = await _context.Etudiants
                    .Include(e => e.Filiere)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (etudiant == null) return NotFound();

                return View(etudiant);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Detail de l'etudiant {Id} introuvable.", id);
                TempData["Erreur"] = "Impossible d'afficher cet etudiant.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Etudiants/Create
        public async Task<IActionResult> Create()
        {
            try
            {
                await ChargerListesAsync();
                return View(new Etudiant { DateInscription = DateTime.Today });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du formulaire d'ajout d'un etudiant impossible.");
                TempData["Erreur"] = "Impossible d'ouvrir le formulaire.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Etudiants/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Matricule,Nom,Prenom,Email,DateInscription,Moyenne,FiliereId")] Etudiant etudiant)
        {
            if (!ModelState.IsValid)
            {
                await ChargerListesAsync();
                return View(etudiant);
            }

            try
            {
                _context.Add(etudiant);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Etudiant ajoute avec succes.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Insertion de l'etudiant {Matricule} refusee.", etudiant.Matricule);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce matricule existe deja.");
                await ChargerListesAsync();
                return View(etudiant);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue a l'ajout d'un etudiant.");
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                await ChargerListesAsync();
                return View(etudiant);
            }
        }

        // GET: /Etudiants/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var etudiant = await _context.Etudiants.FindAsync(id);
                if (etudiant == null) return NotFound();

                await ChargerListesAsync();
                return View(etudiant);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement de l'etudiant {Id} pour modification impossible.", id);
                TempData["Erreur"] = "Impossible de modifier cet etudiant.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Etudiants/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Matricule,Nom,Prenom,Email,DateInscription,Moyenne,FiliereId")] Etudiant modele)
        {
            if (id != modele.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await ChargerListesAsync();
                return View(modele);
            }

            try
            {
                var existant = await _context.Etudiants.FindAsync(id);
                if (existant == null) return NotFound();

                existant.Matricule = modele.Matricule;
                existant.Nom = modele.Nom;
                existant.Prenom = modele.Prenom;
                existant.Email = modele.Email;
                existant.DateInscription = modele.DateInscription;
                existant.Moyenne = modele.Moyenne;
                existant.FiliereId = modele.FiliereId;

                await _context.SaveChangesAsync();

                TempData["Succes"] = "Etudiant modifie avec succes.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Conflit de concurrence sur l'etudiant {Id}.", id);
                ModelState.AddModelError(string.Empty, "L'enregistrement a ete modifie entre-temps. Rechargez la page.");
                await ChargerListesAsync();
                return View(modele);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Mise a jour de l'etudiant {Id} refusee.", id);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce matricule est deja utilise.");
                await ChargerListesAsync();
                return View(modele);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue a la modification de l'etudiant {Id}.", id);
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                await ChargerListesAsync();
                return View(modele);
            }
        }

        // GET: /Etudiants/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var etudiant = await _context.Etudiants
                    .Include(e => e.Filiere)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (etudiant == null) return NotFound();

                return View(etudiant);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement de l'etudiant {Id} pour suppression impossible.", id);
                TempData["Erreur"] = "Impossible de supprimer cet etudiant.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Etudiants/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var etudiant = await _context.Etudiants.FindAsync(id);
                if (etudiant == null) return NotFound();

                _context.Etudiants.Remove(etudiant);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Etudiant supprime.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Suppression de l'etudiant {Id} refusee par la base.", id);
                TempData["Erreur"] = "Suppression impossible : cet enregistrement est reference.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue a la suppression de l'etudiant {Id}.", id);
                TempData["Erreur"] = "Une erreur inattendue est survenue.";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ChargerListesAsync()
        {
            var filieres = await _context.Filieres
                .AsNoTracking()
                .OrderBy(f => f.Nom)
                .ToListAsync();

            ViewBag.Filieres = new SelectList(filieres, "Id", "Nom");
        }
    }
}
