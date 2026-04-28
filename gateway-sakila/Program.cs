using GatewaySakila.Modules.Auth.Infrastructure;
using GatewaySakila.Modules.Business.Infrastructure;
using GatewaySakila.Modules.Customer.Infrastructure;
using GatewaySakila.Modules.Inventory.Infrastructure;
using GatewaySakila.Modules.Reports.Infrastructure;
using GatewaySakila.Shared.Domain.Exceptions;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(o => o.ListenAnyIP(5001));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Gateway Sakila", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            []
        }
    });
});

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddAuthExtension(builder.Configuration);
builder.Services.AddCustomerProxyExtension(builder.Configuration);
builder.Services.AddInventoryProxyExtension(builder.Configuration);
builder.Services.AddBusinessProxyExtension(builder.Configuration);
builder.Services.AddReportsProxyExtension();

// HttpClient for AuthService (calls GraphQL)
builder.Services.AddHttpClient<GatewaySakila.Modules.Auth.Application.Services.AuthService>();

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
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Gateway Sakila v1"));
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
