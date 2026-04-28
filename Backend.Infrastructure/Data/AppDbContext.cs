using Backend.Domain.Entities;
using Backend.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    public DbSet<Vendor> Vendors => Set<Vendor>();

    public DbSet<Part> Parts => Set<Part>();

    public DbSet<SalesInvoice> SalesInvoices => Set<SalesInvoice>();

    public DbSet<SalesItem> SalesItems => Set<SalesItem>();

    public DbSet<PurchaseInvoice> PurchaseInvoices => Set<PurchaseInvoice>();

    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();

    public DbSet<Appointment> Appointments => Set<Appointment>();

    public DbSet<ReviewRequest> ReviewRequests => Set<ReviewRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.Name).HasMaxLength(120).IsRequired();
            entity.Property(user => user.Email).HasMaxLength(150).IsRequired();
            entity.Property(user => user.PasswordHash).HasMaxLength(256);
            entity.Property(user => user.PasswordSalt).HasMaxLength(256);
            entity.Property(user => user.JobTitle).HasMaxLength(80);
            entity.Property(user => user.Phone).HasMaxLength(30);
            entity.Property(user => user.Address).HasMaxLength(250);
            entity.Property(user => user.Role).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(user => user.RegistrationSource).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity
                .HasOne(user => user.RegisteredByStaff)
                .WithMany(user => user.RegisteredCustomers)
                .HasForeignKey(user => user.RegisteredByStaffId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasIndex(vehicle => vehicle.VehicleNumber).IsUnique();
            entity.Property(vehicle => vehicle.VehicleNumber).HasMaxLength(20).IsRequired();
            entity.Property(vehicle => vehicle.Make).HasMaxLength(80).IsRequired();
            entity.Property(vehicle => vehicle.Model).HasMaxLength(80).IsRequired();
            entity.Property(vehicle => vehicle.Color).HasMaxLength(40);
            entity.Property(vehicle => vehicle.Vin).HasMaxLength(40);
            entity
                .HasOne(vehicle => vehicle.Customer)
                .WithMany(customer => customer.Vehicles)
                .HasForeignKey(vehicle => vehicle.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.Property(vendor => vendor.Name).HasMaxLength(150).IsRequired();
            entity.Property(vendor => vendor.ContactPerson).HasMaxLength(120);
            entity.Property(vendor => vendor.ContactEmail).HasMaxLength(150);
            entity.Property(vendor => vendor.PhoneNumber).HasMaxLength(30);
            entity.Property(vendor => vendor.Address).HasMaxLength(250);
            entity.Property(vendor => vendor.Notes).HasMaxLength(500);
        });

        modelBuilder.Entity<Part>()
            .Property(part => part.UnitPrice)
            .HasColumnType("decimal(18,2)");

        base.OnModelCreating(modelBuilder);
    }
}
