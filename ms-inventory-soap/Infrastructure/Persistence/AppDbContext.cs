using Microsoft.EntityFrameworkCore;
using MsInventorySoap.Domain;

namespace MsInventorySoap.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Actor> Actors { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Language> Languages { get; set; }
    public DbSet<Film> Films { get; set; }
    public DbSet<Inventory> Inventories { get; set; }
}
