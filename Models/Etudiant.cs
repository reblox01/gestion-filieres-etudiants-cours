using System.ComponentModel.DataAnnotations;

namespace DESKTOP_KYCGNOQA.Models
{
    public class Etudiant
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le matricule est obligatoire.")]
        [StringLength(20)]
        [Display(Name = "Matricule")]
        public string Matricule { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50)]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prenom est obligatoire.")]
        [StringLength(50)]
        [Display(Name = "Prenom")]
        public string Prenom { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
        [StringLength(120)]
        [Display(Name = "E-mail")]
        public string? Email { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date d'inscription")]
        public DateTime DateInscription { get; set; } = DateTime.Today;

        [Range(0, 20, ErrorMessage = "La moyenne doit etre comprise entre 0 et 20.")]
        [Display(Name = "Moyenne /20")]
        public decimal Moyenne { get; set; }

        [Display(Name = "Filiere")]
        public int FiliereId { get; set; }

        public Filiere? Filiere { get; set; }

        public string NomComplet => $"{Nom} {Prenom}";
    }
}
