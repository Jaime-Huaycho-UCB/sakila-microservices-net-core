using Microsoft.EntityFrameworkCore;

namespace MsReportsWebsocket.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options) { }
