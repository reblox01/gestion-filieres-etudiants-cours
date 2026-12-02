using Microsoft.AspNetCore.Mvc.Rendering;

namespace DESKTOP_KYCGNOQA.Models.ViewModels
{
    public class CoursSearchViewModel
    {
        // Criteres : tous les attributs de la classe Cours
        public int? Id { get; set; }
        public string? Code { get; set; }
        public string? Intitule { get; set; }
        public DateTime? DateDebutDu { get; set; }
        public DateTime? DateDebutAu { get; set; }
        public DateTime? DateFinDu { get; set; }
        public DateTime? DateFinAu { get; set; }
        public int? VolumeHoraireMin { get; set; }
        public int? VolumeHoraireMax { get; set; }
        public string? Statut { get; set; }
        public string? Description { get; set; }
        public int? FiliereId { get; set; }

        // Resultats et listes deroulantes
        public List<Cours> Resultats { get; set; } = new();
        public IEnumerable<SelectListItem> Filieres { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Statuts { get; set; } = new List<SelectListItem>();
    }
}
