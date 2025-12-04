using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GestionApprovisionnements.Models;

namespace GestionApprovisionnements.ViewModels
{
    public class ApprovisionnementViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La date est obligatoire")]
        [Display(Name = "Date d'approvisionnement")]
        [DataType(DataType.Date)]
        public DateTime DateApprovisionnement { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Le fournisseur est obligatoire")]
        [Display(Name = "Fournisseur")]
        public int FournisseurId { get; set; }

        [Display(Name = "Référence")]
        public string Reference { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Observations")]
        public string? Observations { get; set; }

        [Display(Name = "Statut")]
        public StatutApprovisionnement Statut { get; set; } = StatutApprovisionnement.Auto;

        // Liste des lignes d'approvisionnement
        public List<LigneApprovisionnementViewModel> Lignes { get; set; } 
            = new List<LigneApprovisionnementViewModel>();
    }

    public class LigneApprovisionnementViewModel
    {
        [Required(ErrorMessage = "L'article est obligatoire")]
        [Display(Name = "Article")]
        public int ArticleId { get; set; }

        [Required(ErrorMessage = "La quantité est obligatoire")]
        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être supérieure à 0")]
        [Display(Name = "Quantité")]
        public int Quantite { get; set; }

        [Required(ErrorMessage = "Le prix unitaire est obligatoire")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
        [Display(Name = "Prix unitaire")]
        public decimal PrixUnitaire { get; set; }

        // Propriétés d'affichage seulement
        public string? ArticleNom { get; set; }
        public decimal MontantTotal => Quantite * PrixUnitaire;
    }

    public class ApprovisionnementListViewModel
    {
        public List<Approvisionnement> Approvisionnements { get; set; } = new();
        public string? SearchTerm { get; set; }
        public int? FournisseurId { get; set; }
        public int? ArticleId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateDebut { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateFin { get; set; }

        public string? Tri { get; set; } = "date_desc";

        public List<Fournisseur> Fournisseurs { get; set; } = new();
        public List<Article> Articles { get; set; } = new();

        public PaginationInfo PaginationInfo { get; set; } = new();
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