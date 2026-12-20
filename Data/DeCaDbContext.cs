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
        modelBuilder.Entity<User>(entity => {
            entity.HasIndex(u => u.Email).IsUnique();
        });
    }
}


