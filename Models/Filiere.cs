using System.ComponentModel.DataAnnotations;

namespace DESKTOP_KYCGNOQA.Models
{
    public class Filiere
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le code est obligatoire.")]
        [StringLength(10, ErrorMessage = "10 caracteres maximum.")]
        [Display(Name = "Code")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(100)]
        [Display(Name = "Nom de la filiere")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        public ICollection<Etudiant> Etudiants { get; set; } = new List<Etudiant>();
        public ICollection<Cours> Cours { get; set; } = new List<Cours>();
    }
}
