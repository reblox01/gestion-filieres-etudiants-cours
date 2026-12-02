using DESKTOP_KYCGNOQA.Models;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_KYCGNOQA.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Filiere> Filieres => Set<Filiere>();
        public DbSet<Etudiant> Etudiants => Set<Etudiant>();
        public DbSet<Cours> Cours => Set<Cours>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Filiere>(e =>
            {
                e.HasIndex(f => f.Code).IsUnique();
                e.Property(f => f.Code).HasMaxLength(10).IsRequired();
                e.Property(f => f.Nom).HasMaxLength(100).IsRequired();
                e.Property(f => f.Description).HasMaxLength(200);
            });

            modelBuilder.Entity<Etudiant>(e =>
            {
                e.HasIndex(s => s.Matricule).IsUnique();
                e.Property(s => s.Moyenne).HasPrecision(4, 2);

                e.HasOne(s => s.Filiere)
                 .WithMany(f => f.Etudiants)
                 .HasForeignKey(s => s.FiliereId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // Etape 2 : ajout de la troisieme classe (migration AjoutClasseCours)
            modelBuilder.Entity<Cours>(e =>
            {
                e.HasIndex(c => c.Code).IsUnique();

                e.HasOne(c => c.Filiere)
                 .WithMany(f => f.Cours)
                 .HasForeignKey(c => c.FiliereId)
                 .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
