using Microsoft.EntityFrameworkCore;
using GestionApprovisionnements.Data;
using GestionApprovisionnements.Services;
using GestionApprovisionnements.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Configuration MySQL
var connectionString = builder.Configuration.GetConnectionString("MySQLConnection");

// Version MySQL avec Pomelo
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, 
        new MySqlServerVersion(new Version(8, 0, 21)), // Version de votre MySQL
        mySqlOptions => 
        {
            mySqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        }));

// Register services
builder.Services.AddScoped<IApprovisionnementService, ApprovisionnementService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Approvisionnements}/{action=Index}/{id?}");

// Seed database avec MySQL
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    // Assurer que la base de données est créée
    dbContext.Database.EnsureCreated();
    
    // Seed initial data
    if (!dbContext.Fournisseurs.Any())
    {
        var fournisseurs = new List<Fournisseur>
        {
            new Fournisseur { 
                Nom = "Textiles Dakar SARL", 
                Adresse = "Rue 10, Dakar", 
                Telephone = "77 821 00 00",
                Email = "contact@textilesdakar.sn"
            },
            new Fournisseur { 
                Nom = "Mercerie Centrale", 
                Adresse = "Avenue Fadherbe, Pikine", 
                Telephone = "77 822 11 11",
                Email = "info@mercerie-centrale.sn"
            },
            new Fournisseur { 
                Nom = "Tasua Premium", 
                Adresse = "Rue Khalifa, Guediawaye", 
                Telephone = "77 823 22 22",
                Email = "ventes@tasuapremium.sn"
            },
            new Fournisseur { 
                Nom = "Mercerie Moderne", 
                Adresse = "HLM, Dakar", 
                Telephone = "77 824 33 33",
                Email = "modernemercerie@gmail.com"
            }
        };
        
        dbContext.Fournisseurs.AddRange(fournisseurs);
        await dbContext.SaveChangesAsync();
    }
    
    if (!dbContext.Articles.Any())
    {
        var articles = new List<Article>
        {
            new Article { 
                Nom = "Tissu Wax", 
                Reference = "WAX-001", 
                PrixUnitaire = 15000, 
                QuantiteStock = 100,
                Description = "Tissu wax premium qualité export"
            },
            new Article { 
                Nom = "Fil à coudre", 
                Reference = "FIL-001", 
                PrixUnitaire = 500, 
                QuantiteStock = 500,
                Description = "Fil polyester 100m"
            },
            new Article { 
                Nom = "Boutons", 
                Reference = "BTN-001", 
                PrixUnitaire = 100, 
                QuantiteStock = 1000,
                Description = "Boutons plastique assortis"
            },
            new Article { 
                Nom = "Fermeture éclair", 
                Reference = "ZIP-001", 
                PrixUnitaire = 1500, 
                QuantiteStock = 200,
                Description = "Fermeture éclair métallique 50cm"
            },
            new Article { 
                Nom = "Tissu Bazin", 
                Reference = "BAZ-001", 
                PrixUnitaire = 25000, 
                QuantiteStock = 50,
                Description = "Bazin riche qualité supérieure"
            },
            new Article { 
                Nom = "Tissu Brodé", 
                Reference = "BRO-001", 
                PrixUnitaire = 18000, 
                QuantiteStock = 75,
                Description = "Tissu brodé main"
            },
            new Article { 
                Nom = "Ruban", 
                Reference = "RUB-001", 
                PrixUnitaire = 300, 
                QuantiteStock = 300,
                Description = "Ruban satin 5cm"
            }
        };
        
        dbContext.Articles.AddRange(articles);
        await dbContext.SaveChangesAsync();
    }
    
    // Ajouter des approvisionnements de test
    if (!dbContext.Approvisionnements.Any())
    {
        var fournisseurs = dbContext.Fournisseurs.ToList();
        var articles = dbContext.Articles.ToList();
        
        var approvisionnements = new List<Approvisionnement>
        {
            new Approvisionnement
            {
                Reference = "APP-2023-001",
                DateApprovisionnement = new DateTime(2023, 4, 15),
                FournisseurId = fournisseurs[0].Id,
                Observations = "Premier approvisionnement trimestriel",
                MontantTotal = 750000,
                Statut = StatutApprovisionnement.Auto
            },
            new Approvisionnement
            {
                Reference = "APP-2023-002",
                DateApprovisionnement = new DateTime(2023, 4, 10),
                FournisseurId = fournisseurs[1].Id,
                Observations = "Commande spéciale",
                MontantTotal = 320000,
                Statut = StatutApprovisionnement.Auto
            },
            new Approvisionnement
            {
                Reference = "APP-2023-003",
                DateApprovisionnement = new DateTime(2023, 4, 5),
                FournisseurId = fournisseurs[2].Id,
                Observations = null,
                MontantTotal = 450000,
                Statut = StatutApprovisionnement.Options
            },
            new Approvisionnement
            {
                Reference = "APP-2023-004",
                DateApprovisionnement = new DateTime(2023, 4, 1),
                FournisseurId = fournisseurs[0].Id,
                Observations = "Approvisionnement mensuel",
                MontantTotal = 860000,
                Statut = StatutApprovisionnement.Auto
            },
            new Approvisionnement
            {
                Reference = "APP-2023-005",
                DateApprovisionnement = new DateTime(2023, 3, 25),
                FournisseurId = fournisseurs[1].Id,
                Observations = "Commande urgente",
                MontantTotal = 520000,
                Statut = StatutApprovisionnement.Auto
            }
        };
        
        dbContext.Approvisionnements.AddRange(approvisionnements);
        await dbContext.SaveChangesAsync();
        
        
        var appros = dbContext.Approvisionnements.ToList();
        
        var lignes = new List<LigneApprovisionnement>
        {
            
            new LigneApprovisionnement
            {
                ApprovisionnementId = appros[0].Id,
                ArticleId = articles[0].Id,
                Quantite = 30,
                PrixUnitaire = 15000
            },
            new LigneApprovisionnement
            {
                ApprovisionnementId = appros[0].Id,
                ArticleId = articles[4].Id,
                Quantite = 12,
                PrixUnitaire = 25000
            },
            
       
            new LigneApprovisionnement
            {
                ApprovisionnementId = appros[1].Id,
                ArticleId = articles[1].Id,
                Quantite = 200,
                PrixUnitaire = 500
            },
            new LigneApprovisionnement
            {
                ApprovisionnementId = appros[1].Id,
                ArticleId = articles[2].Id,
                Quantite = 1000,
                PrixUnitaire = 100
            },
            new LigneApprovisionnement
            {
                ApprovisionnementId = appros[1].Id,
                ArticleId = articles[3].Id,
                Quantite = 100,
                PrixUnitaire = 1500
            }
        };
        
        dbContext.LignesApprovisionnement.AddRange(lignes);
        await dbContext.SaveChangesAsync();
        
        
        foreach (var ligne in lignes)
        {
            var article = await dbContext.Articles.FindAsync(ligne.ArticleId);
            if (article != null)
            {
                article.QuantiteStock -= ligne.Quantite;
            }
        }
        
        await dbContext.SaveChangesAsync();
    }
}

app.Run();