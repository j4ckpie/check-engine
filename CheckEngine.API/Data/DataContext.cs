using CheckEngine.DataSeeder;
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
    public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();
    public DbSet<RepairTask> RepairTasks => Set<RepairTask>();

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

        modelBuilder.Entity<RepairTask>(entity =>
        {
            // 8 cyfr, w tym 2 po przecinku.
            entity.Property(t => t.Price).HasPrecision(8, 2);
        });

        modelBuilder.Entity<RepairOrder>(entity =>
        {
            // Relacja 1:N. Restrict: nie można usunąć pojazdu, który ma zlecenia.
            entity.HasOne(o => o.Vehicle)
                .WithMany(v => v.RepairOrders)
                .HasForeignKey(o => o.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacja N:M przez tabelę łączącą, którą tworzy EF Core.
            // Restrict: nie można usunąć usługi użytej w zleceniu.
            // Cascade: usunięcie zlecenia usuwa tylko jego powiązania z usługami.
            entity.HasMany(o => o.Tasks)
                .WithMany()
                .UsingEntity(
                    task => task.HasOne(typeof(RepairTask)).WithMany()
                        .HasForeignKey("RepairTaskId").OnDelete(DeleteBehavior.Restrict),
                    order => order.HasOne(typeof(RepairOrder)).WithMany()
                        .HasForeignKey("RepairOrderId").OnDelete(DeleteBehavior.Cascade));
        });

        // Dane początkowe z Bogusa. EF Core zapisze je w migracji.
        modelBuilder.Entity<Customer>().HasData(WorkshopDataSeeder.GenerateCustomers());
        modelBuilder.Entity<Vehicle>().HasData(WorkshopDataSeeder.GenerateVehicles());
        modelBuilder.Entity<VehicleDetails>().HasData(WorkshopDataSeeder.GenerateVehicleDetails());
        modelBuilder.Entity<RepairTask>().HasData(WorkshopDataSeeder.GetRepairTasks());
        modelBuilder.Entity<RepairOrder>().HasData(WorkshopDataSeeder.GenerateRepairOrders());
        modelBuilder.Entity("RepairOrderRepairTask").HasData(WorkshopDataSeeder.GenerateRepairOrderTasks());
    }
}
