using System.ComponentModel.DataAnnotations;

namespace ListeCourses.AppWebAspNetCoreMvcAvecEfCore.Models
{
    public class ListeCourseViewModel
    {
        public int IdObjet { get; set; }

        [Required(ErrorMessage = "Le libellé est obligatoire.")]
        [StringLength(50, ErrorMessage = "Le libellé ne peut pas dépasser 50 caractères.")]
        public string Libelle { get; set; } = string.Empty;

        [Required(ErrorMessage = "La quantité est obligatoire.")]
        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être supérieure à 0.")]
        public int Quantite { get; set; }
    }
}
