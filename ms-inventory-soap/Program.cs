using Microsoft.EntityFrameworkCore;
using MsInventorySoap.Infrastructure.Persistence;
using MsInventorySoap.Shared.Domain.Exceptions;
using MsInventorySoap.Soap;
using SoapCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(o => o.ListenAnyIP(5002));

var connStr = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseMySql(connStr, ServerVersion.AutoDetect(connStr)));

builder.Services.AddScoped<IInventorySoapService, InventorySoapService>();
builder.Services.AddSoapCore();
builder.Services.AddControllers();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (HttpException ex)
    {
        ctx.Response.StatusCode = ex.StatusCode;
        ctx.Response.ContentType = "application/json";
        await ctx.Response.WriteAsJsonAsync(ex.Body ?? new { message = "Error interno" });
    }
});

app.UseCors();
((IApplicationBuilder)app).UseSoapEndpoint<IInventorySoapService>("/soap", new SoapEncoderOptions(), SoapSerializer.XmlSerializer);
app.Run();
