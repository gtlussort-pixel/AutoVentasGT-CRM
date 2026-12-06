using AutoVentasGT.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AutoVentasGT.Web.Data;

public class CrmDbContext(DbContextOptions<CrmDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Interaction> Interactions => Set<Interaction>();
    public DbSet<Prospect> Prospects => Set<Prospect>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<QuoteLine> QuoteLines => Set<QuoteLine>();
    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<Customer>().HasIndex(x => x.Email);
        model.Entity<Vehicle>().HasIndex(x => x.Vin).IsUnique();
        model.Entity<Vehicle>().Property(x => x.Price).HasPrecision(18, 2);
        model.Entity<QuoteLine>().Property(x => x.OfferedPrice).HasPrecision(18, 2);
        model.Entity<Sale>().Property(x => x.Amount).HasPrecision(18, 2);
        model.Entity<QuoteLine>().HasOne(x => x.Vehicle).WithMany().HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Quote>().HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Quote>().HasOne(x => x.Seller).WithMany().HasForeignKey(x => x.SellerId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Prospect>().HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Prospect>().HasOne(x => x.AssignedUser).WithMany().HasForeignKey(x => x.AssignedUserId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Interaction>().HasOne(x => x.Customer).WithMany(x => x.Interactions).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<Sale>().HasOne(x => x.Quote).WithOne(x => x.Sale).HasForeignKey<Sale>(x => x.QuoteId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Sale>().HasOne(x => x.Vehicle).WithMany().HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Sale>().HasIndex(x => x.VehicleId).IsUnique();
    }
}
