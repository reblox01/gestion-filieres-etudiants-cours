using DESKTOP_KYCGNOQA.Data;
using DESKTOP_KYCGNOQA.Models;
using DESKTOP_KYCGNOQA.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_KYCGNOQA.Controllers
{
    public class CoursController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CoursController> _logger;

        public CoursController(AppDbContext context, ILogger<CoursController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Cours -> recherche avancee sur TOUS les attributs
        public async Task<IActionResult> Index(CoursSearchViewModel vm)
        {
            try
            {
                IQueryable<Cours> query = _context.Cours
                    .Include(c => c.Filiere)
                    .AsNoTracking();

                // Texte
                if (!string.IsNullOrWhiteSpace(vm.Code))
                    query = query.Where(c => c.Code.Contains(vm.Code.Trim()));

                if (!string.IsNullOrWhiteSpace(vm.Intitule))
                    query = query.Where(c => c.Intitule.Contains(vm.Intitule.Trim()));

                if (!string.IsNullOrWhiteSpace(vm.Description))
                    query = query.Where(c => c.Description != null && c.Description.Contains(vm.Description.Trim()));

                if (!string.IsNullOrWhiteSpace(vm.Statut))
                    query = query.Where(c => c.Statut == vm.Statut);

                // Dates
                if (vm.DateDebutDu.HasValue)
                    query = query.Where(c => c.DateDebut >= vm.DateDebutDu.Value);

                if (vm.DateDebutAu.HasValue)
                    query = query.Where(c => c.DateDebut <= vm.DateDebutAu.Value);

                if (vm.DateFinDu.HasValue)
                    query = query.Where(c => c.DateFin.HasValue && c.DateFin.Value >= vm.DateFinDu.Value);

                if (vm.DateFinAu.HasValue)
                    query = query.Where(c => c.DateFin.HasValue && c.DateFin.Value <= vm.DateFinAu.Value);

                // Volume horaire
                if (vm.VolumeHoraireMin.HasValue)
                    query = query.Where(c => c.VolumeHoraire >= vm.VolumeHoraireMin.Value);

                if (vm.VolumeHoraireMax.HasValue)
                    query = query.Where(c => c.VolumeHoraire <= vm.VolumeHoraireMax.Value);

                // Cle etrangere
                if (vm.FiliereId.HasValue)
                    query = query.Where(c => c.FiliereId == vm.FiliereId.Value);

                // Identifiant : le filtrage est execute par SQL Server, un seul SELECT
                if (vm.Id.HasValue)
                    query = query.Where(c => c.Id == vm.Id.Value);

                vm.Resultats = await query.OrderBy(c => c.Code).ToListAsync();

                await ChargerListesAsync(vm);
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Echec de la recherche avancee des cours.");
                TempData["Erreur"] = "La recherche a echoue. Verifiez les criteres saisis.";
                await ChargerListesAsync(vm);
                return View(vm);
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var cours = await _context.Cours
                    .Include(c => c.Filiere)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (cours == null) return NotFound();

                return View(cours);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Detail du cours {Id} introuvable.", id);
                TempData["Erreur"] = "Impossible d'afficher ce cours.";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                await ChargerListesAsync();
                return View(new Cours { DateDebut = DateTime.Today, Statut = "En cours" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du formulaire d'ajout d'un cours impossible.");
                TempData["Erreur"] = "Impossible d'ouvrir le formulaire.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Code,Intitule,DateDebut,DateFin,VolumeHoraire,Statut,Description,FiliereId")] Cours cours)
        {
            if (cours.DateFin.HasValue && cours.DateFin.Value < cours.DateDebut)
                ModelState.AddModelError(nameof(cours.DateFin),
                    "La date de fin doit etre posterieure a la date de debut.");

            if (!ModelState.IsValid)
            {
                await ChargerListesAsync();
                return View(cours);
            }

            try
            {
                _context.Add(cours);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Cours ajoute avec succes.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Insertion du cours {Code} refusee.", cours.Code);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce code cours existe deja.");
                await ChargerListesAsync();
                return View(cours);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue a l'ajout d'un cours.");
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                await ChargerListesAsync();
                return View(cours);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var cours = await _context.Cours.FindAsync(id);
                if (cours == null) return NotFound();

                await ChargerListesAsync();
                return View(cours);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du cours {Id} pour modification impossible.", id);
                TempData["Erreur"] = "Impossible de modifier ce cours.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Code,Intitule,DateDebut,DateFin,VolumeHoraire,Statut,Description,FiliereId")] Cours modele)
        {
            if (id != modele.Id) return NotFound();

            if (modele.DateFin.HasValue && modele.DateFin.Value < modele.DateDebut)
                ModelState.AddModelError(nameof(modele.DateFin),
                    "La date de fin doit etre posterieure a la date de debut.");

            if (!ModelState.IsValid)
            {
                await ChargerListesAsync();
                return View(modele);
            }

            try
            {
                var existant = await _context.Cours.FindAsync(id);
                if (existant == null) return NotFound();

                existant.Code = modele.Code;
                existant.Intitule = modele.Intitule;
                existant.DateDebut = modele.DateDebut;
                existant.DateFin = modele.DateFin;
                existant.VolumeHoraire = modele.VolumeHoraire;
                existant.Statut = modele.Statut;
                existant.Description = modele.Description;
                existant.FiliereId = modele.FiliereId;

                await _context.SaveChangesAsync();

                TempData["Succes"] = "Cours modifie avec succes.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Conflit de concurrence sur le cours {Id}.", id);
                ModelState.AddModelError(string.Empty, "L'enregistrement a ete modifie entre-temps. Rechargez la page.");
                await ChargerListesAsync();
                return View(modele);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Mise a jour du cours {Id} refusee.", id);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce code cours est deja utilise.");
                await ChargerListesAsync();
                return View(modele);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue a la modification du cours {Id}.", id);
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                await ChargerListesAsync();
                return View(modele);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var cours = await _context.Cours
                    .Include(c => c.Filiere)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (cours == null) return NotFound();

                return View(cours);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du cours {Id} pour suppression impossible.", id);
                TempData["Erreur"] = "Impossible de supprimer ce cours.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var cours = await _context.Cours.FindAsync(id);
                if (cours == null) return NotFound();

                _context.Cours.Remove(cours);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Cours supprime.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Suppression du cours {Id} refusee par la base.", id);
                TempData["Erreur"] = "Suppression impossible : ce cours est reference.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue a la suppression du cours {Id}.", id);
                TempData["Erreur"] = "Une erreur inattendue est survenue.";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ChargerListesAsync(CoursSearchViewModel? vm = null)
        {
            var filieres = await _context.Filieres
                .AsNoTracking()
                .OrderBy(f => f.Nom)
                .ToListAsync();

            if (vm != null)
            {
                vm.Filieres = filieres
                    .Select(f => new SelectListItem(f.Nom, f.Id.ToString()))
                    .ToList();

                vm.Statuts = Cours.Statuts
                    .Select(s => new SelectListItem(LibelleStatut(s), s))
                    .ToList();
            }
            else
            {
                ViewBag.Filieres = new SelectList(filieres, "Id", "Nom");
                ViewBag.Statuts = Cours.Statuts
                    .Select(s => new SelectListItem(LibelleStatut(s), s))
                    .ToList();
            }
        }

        private static string LibelleStatut(string statut)
        {
            return statut switch
            {
                "Termine" => "Terminé",
                "Annule" => "Annulé",
                _ => statut
            };
        }
    }
}
