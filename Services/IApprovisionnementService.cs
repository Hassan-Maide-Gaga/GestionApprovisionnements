using System.Collections.Generic;
using System.Threading.Tasks;
using GestionApprovisionnements.Models;
using GestionApprovisionnements.ViewModels;

namespace GestionApprovisionnements.Services
{
    public interface IApprovisionnementService
    {
        Task<Approvisionnement> GetByIdAsync(int id);
        Task<List<Approvisionnement>> GetAllAsync();
        Task<List<Approvisionnement>> GetFilteredAsync(ApprovisionnementListViewModel filter);
        Task<Approvisionnement> CreateAsync(ApprovisionnementViewModel viewModel);
        Task UpdateAsync(Approvisionnement approvisionnement);
        Task DeleteAsync(int id);
        Task<decimal> CalculerMontantTotalAsync(int approvisionnementId);
        Task<int> GetTotalCountAsync(ApprovisionnementListViewModel filter);
    }
}