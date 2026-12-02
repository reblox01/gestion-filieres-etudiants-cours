using System.Diagnostics;
using DESKTOP_KYCGNOQA.Data;
using DESKTOP_KYCGNOQA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_KYCGNOQA.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                ViewBag.NbFilieres = await _context.Filieres.CountAsync();
                ViewBag.NbEtudiants = await _context.Etudiants.CountAsync();
                ViewBag.NbCours = await _context.Cours.CountAsync();
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du tableau de bord impossible.");
                TempData["Erreur"] = "Impossible de charger le tableau de bord.";
                ViewBag.NbFilieres = 0;
                ViewBag.NbEtudiants = 0;
                ViewBag.NbCours = 0;
                return View();
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
