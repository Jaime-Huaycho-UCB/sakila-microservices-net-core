using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using MsCustomerRest.Infrastructure.Persistence;
using MsCustomerRest.Modules.Country.Infrastructure;
using MsCustomerRest.Modules.City.Infrastructure;
using MsCustomerRest.Modules.Address.Infrastructure;
using MsCustomerRest.Modules.Customer.Infrastructure;
using MsCustomerRest.Shared.Domain.Exceptions;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(o => o.ListenAnyIP(5010));

var connStr = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseMySql(connStr, ServerVersion.AutoDetect(connStr)));

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddCountryExtension();
builder.Services.AddCityExtension();
builder.Services.AddAddressExtension();
builder.Services.AddCustomerExtension();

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
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "ms-customer-rest v1"));
app.MapControllers();
app.Run();
