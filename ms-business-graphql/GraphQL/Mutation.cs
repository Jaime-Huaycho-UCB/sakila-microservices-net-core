using MsBusinessGraphql.Domain;
using MsBusinessGraphql.Infrastructure.Persistence;
using MsBusinessGraphql.Modules.Payment.Application.DTOs;
using MsBusinessGraphql.Modules.Rental.Application.DTOs;
using MsBusinessGraphql.Modules.Staff.Application.DTOs;
using MsBusinessGraphql.Modules.Store.Application.DTOs;
using MsBusinessGraphql.Shared.Domain.Exceptions;

namespace MsBusinessGraphql.GraphQL;

public class Mutation
{
    // ── Store ──────────────────────────────────────────────────────────────
    public async Task<Store> CreateStore(CreateStoreInput input, [Service] AppDbContext db)
    {
        var e = new Store { ManagerStaffId = input.ManagerStaffId, AddressId = input.AddressId, LastUpdate = DateTime.UtcNow };
        db.Stores.Add(e); await db.SaveChangesAsync(); return e;
    }

    public async Task<Store> UpdateStore(byte id, UpdateStoreInput input, [Service] AppDbContext db)
    {
        var e = await db.Stores.FindAsync(id) ?? throw new HttpException(404, new { message = $"Store {id} no encontrado" });
        if (input.ManagerStaffId.HasValue) e.ManagerStaffId = input.ManagerStaffId.Value;
        if (input.AddressId.HasValue) e.AddressId = input.AddressId.Value;
        e.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync(); return e;
    }

    public async Task<string> RemoveStore(byte id, [Service] AppDbContext db)
    {
        var e = await db.Stores.FindAsync(id) ?? throw new HttpException(404, new { message = $"Store {id} no encontrado" });
        db.Stores.Remove(e); await db.SaveChangesAsync();
        return $"Store {id} eliminado";
    }

    // ── Staff ──────────────────────────────────────────────────────────────
    public async Task<Staff> CreateStaff(CreateStaffInput input, [Service] AppDbContext db)
    {
        var e = new Staff
        {
            FirstName = input.FirstName, LastName = input.LastName, AddressId = input.AddressId,
            Email = input.Email, StoreId = input.StoreId, Active = input.Active,
            Username = input.Username, Password = input.Password, LastUpdate = DateTime.UtcNow
        };
        db.Staff.Add(e); await db.SaveChangesAsync(); return e;
    }

    public async Task<Staff> UpdateStaff(byte id, UpdateStaffInput input, [Service] AppDbContext db)
    {
        var e = await db.Staff.FindAsync(id) ?? throw new HttpException(404, new { message = $"Staff {id} no encontrado" });
        if (input.FirstName != null) e.FirstName = input.FirstName;
        if (input.LastName != null) e.LastName = input.LastName;
        if (input.AddressId.HasValue) e.AddressId = input.AddressId.Value;
        if (input.Email != null) e.Email = input.Email;
        if (input.StoreId.HasValue) e.StoreId = input.StoreId.Value;
        if (input.Active.HasValue) e.Active = input.Active.Value;
        if (input.Username != null) e.Username = input.Username;
        if (input.Password != null) e.Password = input.Password;
        e.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync(); return e;
    }

    public async Task<string> RemoveStaff(byte id, [Service] AppDbContext db)
    {
        var e = await db.Staff.FindAsync(id) ?? throw new HttpException(404, new { message = $"Staff {id} no encontrado" });
        db.Staff.Remove(e); await db.SaveChangesAsync();
        return $"Staff {id} eliminado";
    }

    // ── Rental ─────────────────────────────────────────────────────────────
    public async Task<Rental> CreateRental(CreateRentalInput input, [Service] AppDbContext db)
    {
        var e = new Rental
        {
            RentalDate = input.RentalDate, InventoryId = input.InventoryId,
            CustomerId = input.CustomerId, ReturnDate = input.ReturnDate,
            StaffId = input.StaffId, LastUpdate = DateTime.UtcNow
        };
        db.Rentals.Add(e); await db.SaveChangesAsync(); return e;
    }

    public async Task<Rental> UpdateRental(int id, UpdateRentalInput input, [Service] AppDbContext db)
    {
        var e = await db.Rentals.FindAsync(id) ?? throw new HttpException(404, new { message = $"Rental {id} no encontrado" });
        if (input.RentalDate.HasValue) e.RentalDate = input.RentalDate.Value;
        if (input.InventoryId.HasValue) e.InventoryId = input.InventoryId.Value;
        if (input.CustomerId.HasValue) e.CustomerId = input.CustomerId.Value;
        if (input.ReturnDate.HasValue) e.ReturnDate = input.ReturnDate;
        if (input.StaffId.HasValue) e.StaffId = input.StaffId.Value;
        e.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync(); return e;
    }

    public async Task<string> RemoveRental(int id, [Service] AppDbContext db)
    {
        var e = await db.Rentals.FindAsync(id) ?? throw new HttpException(404, new { message = $"Rental {id} no encontrado" });
        db.Rentals.Remove(e); await db.SaveChangesAsync();
        return $"Rental {id} eliminado";
    }

    // ── Payment ────────────────────────────────────────────────────────────
    public async Task<Payment> CreatePayment(CreatePaymentInput input, [Service] AppDbContext db)
    {
        var e = new Payment
        {
            CustomerId = input.CustomerId, StaffId = input.StaffId, RentalId = input.RentalId,
            Amount = input.Amount, PaymentDate = input.PaymentDate, LastUpdate = DateTime.UtcNow
        };
        db.Payments.Add(e); await db.SaveChangesAsync(); return e;
    }

    public async Task<Payment> UpdatePayment(short id, UpdatePaymentInput input, [Service] AppDbContext db)
    {
        var e = await db.Payments.FindAsync(id) ?? throw new HttpException(404, new { message = $"Payment {id} no encontrado" });
        if (input.CustomerId.HasValue) e.CustomerId = input.CustomerId.Value;
        if (input.StaffId.HasValue) e.StaffId = input.StaffId.Value;
        if (input.RentalId.HasValue) e.RentalId = input.RentalId;
        if (input.Amount.HasValue) e.Amount = input.Amount.Value;
        if (input.PaymentDate.HasValue) e.PaymentDate = input.PaymentDate.Value;
        e.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync(); return e;
    }

    public async Task<string> RemovePayment(short id, [Service] AppDbContext db)
    {
        var e = await db.Payments.FindAsync(id) ?? throw new HttpException(404, new { message = $"Payment {id} no encontrado" });
        db.Payments.Remove(e); await db.SaveChangesAsync();
        return $"Payment {id} eliminado";
    }
}
