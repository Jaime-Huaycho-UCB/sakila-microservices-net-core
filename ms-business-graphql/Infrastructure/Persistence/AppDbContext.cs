using Microsoft.EntityFrameworkCore;
using MsBusinessGraphql.Domain;

namespace MsBusinessGraphql.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Store> Stores { get; set; }
    public DbSet<Staff> Staff { get; set; }
    public DbSet<Rental> Rentals { get; set; }
    public DbSet<Payment> Payments { get; set; }
}
