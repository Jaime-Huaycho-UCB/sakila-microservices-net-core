using Microsoft.EntityFrameworkCore;
using MsBusinessGraphql.GraphQL;
using MsBusinessGraphql.Infrastructure.Persistence;
using MsBusinessGraphql.Shared.Domain.Exceptions;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(o => o.ListenAnyIP(5003));

var connStr = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseMySql(connStr, ServerVersion.AutoDetect(connStr)));

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddProjections()
    .AddFiltering()
    .AddSorting();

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
app.MapGraphQL();
app.Run();
