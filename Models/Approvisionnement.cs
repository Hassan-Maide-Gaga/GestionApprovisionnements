using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionApprovisionnements.Models
{
    public class Approvisionnement
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La référence est obligatoire")]
        [StringLength(50)]
        [Display(Name = "Référence")]
        public string Reference { get; set; } = string.Empty;

        [Required(ErrorMessage = "La date est obligatoire")]
        [Display(Name = "Date d'approvisionnement")]
        [DataType(DataType.Date)]
        public DateTime DateApprovisionnement { get; set; } = DateTime.Now;

        [Display(Name = "Fournisseur")]
        public int FournisseurId { get; set; }

        [ForeignKey("FournisseurId")]
        public Fournisseur? Fournisseur { get; set; }

        [StringLength(500)]
        [Display(Name = "Observations")]
        public string? Observations { get; set; }

        [Display(Name = "Montant Total")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantTotal { get; set; }

        [Display(Name = "Statut")]
        public StatutApprovisionnement Statut { get; set; } = StatutApprovisionnement.Auto;

        // Navigation property
        public virtual ICollection<LigneApprovisionnement> LignesApprovisionnement { get; set; } 
            = new List<LigneApprovisionnement>();
    }

    public enum StatutApprovisionnement
    {
        [Display(Name = "Auto")]
        Auto,
        
        [Display(Name = "Options")]
        Options
    }
    public class PaginationInfo
    {
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalItems { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
        public bool HasPrevious => CurrentPage > 1;
        public bool HasNext => CurrentPage < TotalPages;
    }
}