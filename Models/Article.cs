using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionApprovisionnements.Models
{
    public class Article
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de l'article est obligatoire")]
        [StringLength(100)]
        [Display(Name = "Nom de l'article")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Référence")]
        public string? Reference { get; set; }

        [Display(Name = "Prix unitaire")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }

        [Display(Name = "Quantité en stock")]
        public int QuantiteStock { get; set; }

        [StringLength(500)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        // Navigation property
        public virtual ICollection<LigneApprovisionnement> LignesApprovisionnement { get; set; } 
            = new List<LigneApprovisionnement>();
    }
}