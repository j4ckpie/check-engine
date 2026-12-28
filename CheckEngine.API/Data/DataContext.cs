using CheckEngine.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CheckEngine.API.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    // Jeden DbSet to jedna tabela w bazie.
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleDetails> VehicleDetails => Set<VehicleDetails>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vehicle>(entity =>
        {
            // Dwa pojazdy nie mogą mieć tego samego numeru VIN.
            entity.HasIndex(v => v.Vin).IsUnique();

            // Relacja 1:N. Restrict: nie można usunąć klienta, który ma pojazdy.
            entity.HasOne(v => v.Customer)
                .WithMany(c => c.Vehicles)
                .HasForeignKey(v => v.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacja 1:1. Cascade: dane techniczne są usuwane razem z pojazdem.
            entity.HasOne(v => v.Details)
                .WithOne()
                .HasForeignKey<VehicleDetails>(d => d.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
