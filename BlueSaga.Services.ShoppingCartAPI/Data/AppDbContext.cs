using BlueSaga.Services.ShoppingCartAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BlueSaga.Services.ShoppingCartAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<CartHeader> CartHeaders => Set<CartHeader>();
    public DbSet<CartDetails> CartDetails => Set<CartDetails>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CartHeader>()
            .HasMany(e => e.CartDetails)
            .WithOne(e => e.CartHeader)
            .HasForeignKey(e => e.CartHeaderId)
            .IsRequired();

    }
}