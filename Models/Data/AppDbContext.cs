using Microsoft.EntityFrameworkCore;
using SistemaAnimaisMVC.Models;

namespace SistemaAnimaisMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets = tabelas do banco
        public DbSet<Animal> Animais { get; set; }
        public DbSet<Leao> Leoes { get; set; }
        public DbSet<Elefante> Elefantes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Usa uma única tabela para todos os animais (herança TPH)
            modelBuilder.Entity<Animal>()
                .HasDiscriminator<string>("TipoAnimal")
                .HasValue<Leao>("Leao")
                .HasValue<Elefante>("Elefante");

            base.OnModelCreating(modelBuilder);
        }
    }
}
