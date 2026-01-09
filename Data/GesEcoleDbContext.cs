using Microsoft.EntityFrameworkCore;
using Models;

namespace Data
{
    public class GesEcoleDbContext : DbContext
    {
        public GesEcoleDbContext() { }
        
        public GesEcoleDbContext(DbContextOptions<GesEcoleDbContext> options) 
            : base(options)
        {
        }
        
        public DbSet<Inscription> Inscriptions { get; set; }
        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Classe> Classes { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.Etudiant)
                .WithMany(e => e.Inscriptions)
                .HasForeignKey(i => i.EtudiantId)
                .OnDelete(DeleteBehavior.Cascade);
                
            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.Classe)
                .WithMany(c => c.Inscriptions)
                .HasForeignKey(i => i.ClasseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    "Server=localhost;Port=3306;Database=GesEcoleExam;User=root;Password=;",
                    new MySqlServerVersion(new Version(8, 0, 0))
                );
            }
        }
    }
}