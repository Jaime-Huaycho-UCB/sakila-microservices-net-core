using Microsoft.EntityFrameworkCore;
using MsReportsWebsocket.Infrastructure.Persistence;
using MsReportsWebsocket.Modules.Reports.Application.Services;
using MsReportsWebsocket.Modules.Reports.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(o => o.ListenAnyIP(5004));

var connStr = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseMySql(connStr, ServerVersion.AutoDetect(connStr)));

builder.Services.AddScoped<ReportsService>();
builder.Services.AddSignalR();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();
app.MapHub<ReportsHub>("/hubs/reports");
app.Run();
