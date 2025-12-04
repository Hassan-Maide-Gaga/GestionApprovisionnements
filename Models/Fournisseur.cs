using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionApprovisionnements.Models
{
    public class Fournisseur
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100)]
        [Display(Name = "Nom du fournisseur")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Adresse")]
        public string? Adresse { get; set; }

        [StringLength(20)]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Email invalide")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        // Navigation property
        public virtual ICollection<Approvisionnement> Approvisionnements { get; set; } 
            = new List<Approvisionnement>();
    }
}