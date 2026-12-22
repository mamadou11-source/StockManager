using Microsoft.EntityFrameworkCore;
using StockManager.Models;
using System.Configuration;

namespace StockManager.DAL;

public class StockContext : DbContext
{
    public DbSet<Produit> Produits => Set<Produit>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string cs = ConfigurationManager
            .ConnectionStrings["StockDB"]!.ConnectionString;

        optionsBuilder.UseSqlServer(cs);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produit>(entity =>
        {
            entity.ToTable("Produits");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Prix)
                .HasColumnType("decimal(10,2)");

            entity.Ignore(p => p.PrixTTC);
        });
    }
}