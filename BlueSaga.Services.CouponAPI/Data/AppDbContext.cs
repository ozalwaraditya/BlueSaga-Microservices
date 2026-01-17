using BlueSaga.Services.CouponAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BlueSaga.Services.CouponAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Coupon> Coupons => Set<Coupon>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("bs_app");
        modelBuilder.Entity<Coupon>()
            .HasIndex(e => e.CouponName)
            .IsUnique();
    }
}