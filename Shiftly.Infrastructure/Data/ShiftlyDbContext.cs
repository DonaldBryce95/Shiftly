using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shiftly.Domain.Entities;
using Shiftly.Infrastructure.Identity;

namespace Shiftly.Infrastructure.Data
{
  public class ShiftlyDbContext : IdentityDbContext<ApplicationUser>
  {
    public ShiftlyDbContext(DbContextOptions<ShiftlyDbContext> options) : base(options)
    {
      
    }

    public DbSet<Business> Businesses { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<Business>().HasOne<ApplicationUser>().WithOne().HasForeignKey<Business>(b => b.UserId);
    }
  }
}