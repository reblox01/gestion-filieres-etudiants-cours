using System.ComponentModel.DataAnnotations;

namespace DESKTOP_KYCGNOQA.Models
{
    public class Cours
    {
        // Valeurs en ASCII dans le code, libelles francais affiches dans l'interface.
        public static readonly string[] Statuts = { "En cours", "Termine", "Suspendu", "Annule" };

        public int Id { get; set; }

        [Required(ErrorMessage = "Le code est obligatoire.")]
        [StringLength(15)]
        [Display(Name = "Code cours")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'intitule est obligatoire.")]
        [StringLength(120)]
        [Display(Name = "Intitule du cours")]
        public string Intitule { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Date de debut")]
        public DateTime DateDebut { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Date de fin")]
        public DateTime? DateFin { get; set; }

        [Range(0, 500, ErrorMessage = "Le volume horaire doit etre compris entre 0 et 500.")]
        [Display(Name = "Volume horaire")]
        public int VolumeHoraire { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Statut")]
        public string Statut { get; set; } = "En cours";

        [StringLength(500)]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Filiere")]
        public int? FiliereId { get; set; }

        public Filiere? Filiere { get; set; }
    }
}
