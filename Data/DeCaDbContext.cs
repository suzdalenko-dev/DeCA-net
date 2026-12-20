using Microsoft.EntityFrameworkCore;
using decanet.Models;
namespace decanet.Data;

public class DeCaDbContext : DbContext
{
    public DeCaDbContext(DbContextOptions<DeCaDbContext> options) : base(options){}
    public DbSet<User> Users  { get; set; }
    public DbSet<Truck> Trucks { get; set; }
    public DbSet<Deca> Decas { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
        // User Unique Email
        modelBuilder.Entity<User>(user => { user.HasIndex(u => u.Email).IsUnique(); });

        // Deca Unique UserId+DecaNum
        modelBuilder.Entity<Deca>().HasIndex(d => new { d.UserId, d.DecaNum }).IsUnique();
    
    }
}


