using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Backend.Domain.Entities;

namespace Backend.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Part> Parts { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<ServiceRecord> ServiceRecords { get; set; }
    public DbSet<Vendor> Vendors { get; set; }
    public DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }
    public DbSet<PurchaseItem> PurchaseItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Email)
            .IsUnique();

        modelBuilder.Entity<Part>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Vehicles)
            .WithOne(v => v.Customer)
            .HasForeignKey(v => v.CustomerId);

        modelBuilder.Entity<ServiceRecord>()
            .HasOne(sr => sr.Customer)
            .WithMany(c => c.ServiceRecords)
            .HasForeignKey(sr => sr.CustomerId);

        modelBuilder.Entity<ServiceRecord>()
            .HasOne(sr => sr.Vehicle)
            .WithMany()
            .HasForeignKey(sr => sr.VehicleId);

        modelBuilder.Entity<PurchaseInvoice>()
            .HasOne(pi => pi.Vendor)
            .WithMany()
            .HasForeignKey(pi => pi.VendorId);

        modelBuilder.Entity<PurchaseInvoice>()
            .HasOne(pi => pi.Admin)
            .WithMany()
            .HasForeignKey(pi => pi.AdminId);

        modelBuilder.Entity<PurchaseItem>()
            .HasOne(pi => pi.PurchaseInvoice)
            .WithMany()
            .HasForeignKey(pi => pi.PurchaseId);

        modelBuilder.Entity<PurchaseItem>()
            .HasOne(pi => pi.Part)
            .WithMany()
            .HasForeignKey(pi => pi.PartId);
    }
}