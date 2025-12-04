using Microsoft.EntityFrameworkCore;
using GestionApprovisionnements.Models;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace GestionApprovisionnements.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Approvisionnement> Approvisionnements { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<LigneApprovisionnement> LignesApprovisionnement { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations
            modelBuilder.Entity<Approvisionnement>()
                .HasOne(a => a.Fournisseur)
                .WithMany(f => f.Approvisionnements)
                .HasForeignKey(a => a.FournisseurId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LigneApprovisionnement>()
                .HasOne(l => l.Approvisionnement)
                .WithMany(a => a.LignesApprovisionnement)
                .HasForeignKey(l => l.ApprovisionnementId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LigneApprovisionnement>()
                .HasOne(l => l.Article)
                .WithMany(a => a.LignesApprovisionnement)
                .HasForeignKey(l => l.ArticleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Pour MySQL, on ne peut pas utiliser de colonnes calculées persistées
            // On va générer la référence dans le code
            modelBuilder.Entity<Approvisionnement>()
                .Property(a => a.Reference)
                .HasMaxLength(50);
        }
    }
}