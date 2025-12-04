using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GestionApprovisionnements.Data;
using GestionApprovisionnements.Models;
using GestionApprovisionnements.ViewModels;

namespace GestionApprovisionnements.Services
{
    public class ApprovisionnementService : IApprovisionnementService
    {
        private readonly ApplicationDbContext _context;

        public ApprovisionnementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Approvisionnement> GetByIdAsync(int id)
        {
            var appro = await _context.Approvisionnements
                .Include(a => a.Fournisseur)
                .Include(a => a.LignesApprovisionnement)
                    .ThenInclude(l => l.Article)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appro == null)
            {
                throw new InvalidOperationException($"Approvisionnement with Id {id} not found.");
            }

            return appro;
        }

        public async Task<List<Approvisionnement>> GetAllAsync()
        {
            return await _context.Approvisionnements
                .Include(a => a.Fournisseur)
                .OrderByDescending(a => a.DateApprovisionnement)
                .ToListAsync();
        }

        public async Task<List<Approvisionnement>> GetFilteredAsync(ApprovisionnementListViewModel filter)
        {
            var query = _context.Approvisionnements
                .Include(a => a.Fournisseur)
                .Include(a => a.LignesApprovisionnement)
                .AsQueryable();

           
            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                query = query.Where(a => 
                    a.Reference.Contains(filter.SearchTerm) ||
                    a.Observations.Contains(filter.SearchTerm) ||
                    a.Fournisseur.Nom.Contains(filter.SearchTerm));
            }

            
            if (filter.FournisseurId.HasValue)
            {
                query = query.Where(a => a.FournisseurId == filter.FournisseurId.Value);
            }

          
            if (filter.ArticleId.HasValue)
            {
                query = query.Where(a => a.LignesApprovisionnement
                    .Any(l => l.ArticleId == filter.ArticleId.Value));
            }

            // Filtre par date
            if (filter.DateDebut.HasValue)
            {
                query = query.Where(a => a.DateApprovisionnement >= filter.DateDebut.Value);
            }

            if (filter.DateFin.HasValue)
            {
                var dateFin = filter.DateFin.Value.AddDays(1);
                query = query.Where(a => a.DateApprovisionnement < dateFin);
            }

            // Tri
            switch (filter.Tri)
            {
                case "date_asc":
                    query = query.OrderBy(a => a.DateApprovisionnement);
                    break;
                case "montant_desc":
                    query = query.OrderByDescending(a => a.MontantTotal);
                    break;
                case "montant_asc":
                    query = query.OrderBy(a => a.MontantTotal);
                    break;
                default: // date_desc
                    query = query.OrderByDescending(a => a.DateApprovisionnement);
                    break;
            }

       
             if (filter.PaginationInfo != null)
                {
                    int skip = (filter.PaginationInfo.CurrentPage - 1) * filter.PaginationInfo.PageSize;
                    query = query.Skip(skip).Take(filter.PaginationInfo.PageSize);
                }

            return await query.ToListAsync();
        }

        public async Task<int> GetTotalCountAsync(ApprovisionnementListViewModel filter)
        {
            var query = _context.Approvisionnements.AsQueryable();

            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                query = query.Where(a => 
                    a.Reference.Contains(filter.SearchTerm) ||
                    a.Observations.Contains(filter.SearchTerm) ||
                    a.Fournisseur.Nom.Contains(filter.SearchTerm));
            }

            if (filter.FournisseurId.HasValue)
            {
                query = query.Where(a => a.FournisseurId == filter.FournisseurId.Value);
            }

            if (filter.ArticleId.HasValue)
            {
                query = query.Where(a => a.LignesApprovisionnement
                    .Any(l => l.ArticleId == filter.ArticleId.Value));
            }

            if (filter.DateDebut.HasValue)
            {
                query = query.Where(a => a.DateApprovisionnement >= filter.DateDebut.Value);
            }

            if (filter.DateFin.HasValue)
            {
                var dateFin = filter.DateFin.Value.AddDays(1);
                query = query.Where(a => a.DateApprovisionnement < dateFin);
            }

            return await query.CountAsync();
        }

        public async Task<Approvisionnement> CreateAsync(ApprovisionnementViewModel viewModel)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Générer la référence manuellement pour MySQL
                var year = DateTime.Now.Year;
                var count = await _context.Approvisionnements
                    .CountAsync(a => a.DateApprovisionnement.Year == year);
                
                var reference = $"APP-{year}-{(count + 1).ToString("D3")}";

                // Créer l'approvisionnement
                var approvisionnement = new Approvisionnement
                {
                    Reference = reference,
                    DateApprovisionnement = viewModel.DateApprovisionnement,
                    FournisseurId = viewModel.FournisseurId,
                    Observations = viewModel.Observations,
                    Statut = viewModel.Statut,
                    MontantTotal = 0 // Initialisé à 0, sera calculé après
                };

                _context.Approvisionnements.Add(approvisionnement);
                await _context.SaveChangesAsync();

                // Ajouter les lignes d'approvisionnement
                decimal montantTotal = 0;
                
                foreach (var ligne in viewModel.Lignes)
                {
                    var ligneAppro = new LigneApprovisionnement
                    {
                        ApprovisionnementId = approvisionnement.Id,
                        ArticleId = ligne.ArticleId,
                        Quantite = ligne.Quantite,
                        PrixUnitaire = ligne.PrixUnitaire
                    };

                    montantTotal += ligneAppro.MontantTotal;

                    // Mettre à jour le stock de l'article
                    var article = await _context.Articles.FindAsync(ligne.ArticleId);
                    if (article != null)
                    {
                        article.QuantiteStock += ligne.Quantite;
                        _context.Articles.Update(article);
                    }

                    _context.LignesApprovisionnement.Add(ligneAppro);
                }

                // Mettre à jour le montant total
                approvisionnement.MontantTotal = montantTotal;
                _context.Approvisionnements.Update(approvisionnement);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return approvisionnement;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Erreur lors de la création de l'approvisionnement: {ex.Message}", ex);
            }
        }

        public async Task UpdateAsync(Approvisionnement approvisionnement)
        {
            _context.Approvisionnements.Update(approvisionnement);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var approvisionnement = await GetByIdAsync(id);
            if (approvisionnement != null)
            {
                // Restaurer les stocks avant suppression
                foreach (var ligne in approvisionnement.LignesApprovisionnement)
                {
                    var article = await _context.Articles.FindAsync(ligne.ArticleId);
                    if (article != null)
                    {
                        article.QuantiteStock -= ligne.Quantite;
                    }
                }

                _context.Approvisionnements.Remove(approvisionnement);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<decimal> CalculerMontantTotalAsync(int approvisionnementId)
        {
            return await _context.LignesApprovisionnement
                .Where(l => l.ApprovisionnementId == approvisionnementId)
                .SumAsync(l => l.MontantTotal);
        }
    }
}