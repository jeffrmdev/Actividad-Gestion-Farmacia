namespace GestionFarmacia.Web.Data;

using Microsoft.EntityFrameworkCore;
using GestionFarmacia.Web.Models;

public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relación 1 a N: un cliente tiene muchas ventas. No se permite borrar un cliente con ventas
        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Customer)
            .WithMany(c => c.Sales)
            .HasForeignKey(s => s.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación 1 a N: una venta tiene muchos ítems. Al borrar la venta se borran sus ítems
        // se borra la linea para no dejar registros huerfanos
        modelBuilder.Entity<SaleItem>()
            .HasOne(si => si.Sale)
            .WithMany(s => s.Items)
            .HasForeignKey(si => si.SaleId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación 1 a N: un medicamento aparece en muchos ítems de venta. No se permite borrar un
        // medicamento que ya fue vendido para preservar el historial de ventas
        modelBuilder.Entity<SaleItem>()
            .HasOne(si => si.Medication)
            .WithMany(m => m.SaleItems)
            .HasForeignKey(si => si.MedicationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Precisión decimal explícita
        modelBuilder.Entity<Medication>()
            .Property(m => m.Price)
            .HasPrecision(10, 2);

        modelBuilder.Entity<SaleItem>()
            .Property(si => si.UnitPrice)
            .HasPrecision(10, 2);
    }
}
