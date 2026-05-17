using Backend.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Part> Parts { get; set; }
    public DbSet<SalesInvoice> SalesInvoices { get; set; }
    public DbSet<SalesItem> SalesItems { get; set; }

    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    public DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Part>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        // SalesInvoice -> Customer (FK)
        modelBuilder.Entity<SalesInvoice>()
            .HasOne(si => si.Customer)
            .WithMany()
            .HasForeignKey(si => si.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        // SalesInvoice -> Staff/User (FK)
        modelBuilder.Entity<SalesInvoice>()
            .HasOne(si => si.Staff)
            .WithMany()
            .HasForeignKey(si => si.StaffId)
            .OnDelete(DeleteBehavior.Cascade);

        // SalesItem -> SalesInvoice (FK)
        modelBuilder.Entity<SalesItem>()
            .HasOne(si => si.Invoice)
            .WithMany(i => i.Items)
            .HasForeignKey(si => si.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // SalesItem -> Part (FK)
        modelBuilder.Entity<SalesItem>()
            .HasOne(si => si.Part)
            .WithMany()
            .HasForeignKey(si => si.PartId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
