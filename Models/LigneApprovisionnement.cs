using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionApprovisionnements.Models
{
    public class LigneApprovisionnement
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Approvisionnement")]
        public int ApprovisionnementId { get; set; }

        [Required]
        [Display(Name = "Article")]
        public int ArticleId { get; set; }

        [Required(ErrorMessage = "La quantité est obligatoire")]
        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être supérieure à 0")]
        [Display(Name = "Quantité")]
        public int Quantite { get; set; }

        [Required(ErrorMessage = "Le prix unitaire est obligatoire")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
        [Display(Name = "Prix unitaire")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }

        [Display(Name = "Montant total")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantTotal => Quantite * PrixUnitaire;

        // Navigation properties
        [ForeignKey("ApprovisionnementId")]
        public virtual Approvisionnement? Approvisionnement { get; set; }

        [ForeignKey("ArticleId")]
        public virtual Article? Article { get; set; }
    }
}