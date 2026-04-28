using Microsoft.EntityFrameworkCore;
using MsBusinessGraphql.Domain;
using MsBusinessGraphql.Infrastructure.Persistence;
using MsBusinessGraphql.Shared.Domain.Exceptions;

namespace MsBusinessGraphql.GraphQL;

public class Query
{
    // ── Store ──────────────────────────────────────────────────────────────
    public async Task<List<Store>> Stores([Service] AppDbContext db) =>
        await db.Stores.ToListAsync();

    public async Task<Store> Store(byte id, [Service] AppDbContext db) =>
        await db.Stores.FindAsync(id) ?? throw new HttpException(404, new { message = $"Store {id} no encontrado" });

    // ── Staff ──────────────────────────────────────────────────────────────
    public async Task<List<Staff>> StaffList([Service] AppDbContext db) =>
        await db.Staff.ToListAsync();

    public async Task<Staff> Staff(byte id, [Service] AppDbContext db) =>
        await db.Staff.FindAsync(id) ?? throw new HttpException(404, new { message = $"Staff {id} no encontrado" });

    public async Task<Staff?> StaffByEmail(string email, [Service] AppDbContext db) =>
        await db.Staff.FirstOrDefaultAsync(s => s.Email == email);

    // ── Rental ─────────────────────────────────────────────────────────────
    public async Task<List<Rental>> Rentals([Service] AppDbContext db) =>
        await db.Rentals.ToListAsync();

    public async Task<Rental> Rental(int id, [Service] AppDbContext db) =>
        await db.Rentals.FindAsync(id) ?? throw new HttpException(404, new { message = $"Rental {id} no encontrado" });

    // ── Payment ────────────────────────────────────────────────────────────
    public async Task<List<Payment>> Payments([Service] AppDbContext db) =>
        await db.Payments.ToListAsync();

    public async Task<Payment> Payment(short id, [Service] AppDbContext db) =>
        await db.Payments.FindAsync(id) ?? throw new HttpException(404, new { message = $"Payment {id} no encontrado" });
}
