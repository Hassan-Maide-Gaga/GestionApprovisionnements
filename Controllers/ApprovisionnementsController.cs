using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionApprovisionnements.Data;
using GestionApprovisionnements.Models;
using GestionApprovisionnements.ViewModels;
using GestionApprovisionnements.Services;

namespace GestionApprovisionnements.Controllers
{
    public class ApprovisionnementsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IApprovisionnementService _approvisionnementService;

        public ApprovisionnementsController(
            ApplicationDbContext context, 
            IApprovisionnementService approvisionnementService)
        {
            _context = context;
            _approvisionnementService = approvisionnementService;
        }

        // GET: Approvisionnements
        public async Task<IActionResult> Index(
            string search = null,
            int? fournisseurId = null,
            int? articleId = null,
            DateTime? dateDebut = null,
            DateTime? dateFin = null,
            string tri = "date_desc",
            int page = 1,
            int pageSize = 10
            )
        {
            var filter = new ApprovisionnementListViewModel
            {
                SearchTerm = search,
                FournisseurId = fournisseurId,
                ArticleId = articleId,
                DateDebut = dateDebut,
                DateFin = dateFin,
                Tri = tri,
                PaginationInfo = new GestionApprovisionnements.ViewModels.PaginationInfo
                {
                    CurrentPage = page,
                     PageSize = pageSize 
                }
            };

            
            var approvisionnements = await _approvisionnementService.GetFilteredAsync(filter);
            var totalItems = await _approvisionnementService.GetTotalCountAsync(filter);

            filter.PaginationInfo.TotalItems = totalItems;
            filter.Approvisionnements = approvisionnements;
            
           
            filter.Fournisseurs = await _context.Fournisseurs
                .OrderBy(f => f.Nom)
                .ToListAsync();
            
            filter.Articles = await _context.Articles
                .OrderBy(a => a.Nom)
                .ToListAsync();

            ViewBag.Fournisseurs = new SelectList(filter.Fournisseurs, "Id", "Nom", fournisseurId);
            ViewBag.Articles = new SelectList(filter.Articles, "Id", "Nom", articleId);
            ViewBag.TriSelect = new SelectList(new[]
            {
                new { Value = "date_desc", Text = "Date (récent + ancien)" },
                new { Value = "date_asc", Text = "Date (ancien + récent)" },
                new { Value = "montant_desc", Text = "Montant (décroissant)" },
                new { Value = "montant_asc", Text = "Montant (croissant)" }
            }, "Value", "Text", tri);

            return View(filter);
        }

        // GET: Approvisionnements/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var approvisionnement = await _approvisionnementService.GetByIdAsync(id);
            
            if (approvisionnement == null)
            {
                return NotFound();
            }

            return View(approvisionnement);
        }

        // GET: Approvisionnements/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new ApprovisionnementViewModel
            {
                DateApprovisionnement = DateTime.Now,
                Lignes = new List<LigneApprovisionnementViewModel>
                {
                    new LigneApprovisionnementViewModel() // Première ligne vide
                }
            };

            ViewBag.Fournisseurs = new SelectList(
                await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync(), 
                "Id", "Nom");
            
            ViewBag.Articles = new SelectList(
                await _context.Articles.OrderBy(a => a.Nom).ToListAsync(), 
                "Id", "Nom");

            return View(viewModel);
        }

        // POST: Approvisionnements/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ApprovisionnementViewModel viewModel)
        {
            // Valider les lignes
            if (viewModel.Lignes == null || !viewModel.Lignes.Any())
            {
                ModelState.AddModelError("", "Au moins un article doit être ajouté.");
            }
            else
            {
                // Valider chaque ligne
                for (int i = 0; i < viewModel.Lignes.Count; i++)
                {
                    var ligne = viewModel.Lignes[i];
                    if (ligne.ArticleId == 0)
                    {
                        ModelState.AddModelError($"Lignes[{i}].ArticleId", "L'article est obligatoire");
                    }
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Filtrer les lignes vides
                    viewModel.Lignes = viewModel.Lignes
                        .Where(l => l.ArticleId > 0 && l.Quantite > 0)
                        .ToList();

                    var approvisionnement = await _approvisionnementService.CreateAsync(viewModel);
                    
                    TempData["SuccessMessage"] = "Approvisionnement créé avec succès !";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Erreur lors de la création : {ex.Message}");
                }
            }

            // Recharger les listes en cas d'erreur
            ViewBag.Fournisseurs = new SelectList(
                await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync(), 
                "Id", "Nom", viewModel.FournisseurId);
            
            ViewBag.Articles = new SelectList(
                await _context.Articles.OrderBy(a => a.Nom).ToListAsync(), 
                "Id", "Nom");

            return View(viewModel);
        }

        // GET: Approvisionnements/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var approvisionnement = await _approvisionnementService.GetByIdAsync(id);
            
            if (approvisionnement == null)
            {
                return NotFound();
            }

            return View(approvisionnement);
        }

        // POST: Approvisionnements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _approvisionnementService.DeleteAsync(id);
            
            TempData["SuccessMessage"] = "Approvisionnement supprimé avec succès !";
            return RedirectToAction(nameof(Index));
        }

        // Action pour ajouter une ligne dynamique
        [HttpPost]
        public IActionResult AddLigne([FromBody] LigneApprovisionnementViewModel ligne)
        {
            return PartialView("_LigneApprovisionnementPartial", ligne);
        }

        // Récupérer le prix unitaire d'un article
        [HttpGet]
        public async Task<JsonResult> GetArticlePrix(int articleId)
        {
            var article = await _context.Articles.FindAsync(articleId);
            
            if (article == null)
            {
                return Json(new { success = false });
            }

            return Json(new 
            { 
                success = true, 
                prixUnitaire = article.PrixUnitaire,
                nom = article.Nom 
            });
        }


        [HttpGet]
        public JsonResult GenerateReference()
        {
            var year = DateTime.Now.Year;
            var count = _context.Approvisionnements
                .Count(a => a.DateApprovisionnement.Year == year);
            
            var reference = $"APP-{year}-{(count + 1).ToString("D3")}";
            
            return Json(new { reference });
        }
    }
}