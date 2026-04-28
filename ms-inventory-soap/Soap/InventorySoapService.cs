using Microsoft.EntityFrameworkCore;
using MsInventorySoap.Domain;
using MsInventorySoap.Infrastructure.Persistence;
using MsInventorySoap.Modules.Actor.Application.DTOs;
using MsInventorySoap.Modules.Category.Application.DTOs;
using MsInventorySoap.Modules.Film.Application.DTOs;
using MsInventorySoap.Modules.Inventory.Application.DTOs;
using MsInventorySoap.Modules.Language.Application.DTOs;
using MsInventorySoap.Shared.Domain.Exceptions;

namespace MsInventorySoap.Soap;

public class InventorySoapService(AppDbContext db) : IInventorySoapService
{
    // ── Actor ──────────────────────────────────────────────────────────────
    public async Task<List<ActorResponseDto>> FindAllActors() =>
        await db.Actors.Select(a => new ActorResponseDto(a)).ToListAsync();

    public async Task<ActorResponseDto> FindActorById(short id) =>
        new ActorResponseDto(await db.Actors.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"Actor {id} no encontrado" }));

    public async Task<ActorResponseDto> CreateActor(CreateActorDto dto)
    {
        var e = new Actor { FirstName = dto.FirstName, LastName = dto.LastName, LastUpdate = DateTime.UtcNow };
        db.Actors.Add(e); await db.SaveChangesAsync();
        return new ActorResponseDto(e);
    }

    public async Task<ActorResponseDto> UpdateActor(short id, UpdateActorDto dto)
    {
        var e = await db.Actors.FindAsync(id) ?? throw new HttpException(404, new { message = $"Actor {id} no encontrado" });
        if (dto.FirstName != null) e.FirstName = dto.FirstName;
        if (dto.LastName != null) e.LastName = dto.LastName;
        e.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return new ActorResponseDto(e);
    }

    public async Task<bool> DeleteActor(short id)
    {
        var e = await db.Actors.FindAsync(id) ?? throw new HttpException(404, new { message = $"Actor {id} no encontrado" });
        db.Actors.Remove(e); await db.SaveChangesAsync(); return true;
    }

    // ── Category ───────────────────────────────────────────────────────────
    public async Task<List<CategoryResponseDto>> FindAllCategories() =>
        await db.Categories.Select(c => new CategoryResponseDto(c)).ToListAsync();

    public async Task<CategoryResponseDto> FindCategoryById(byte id) =>
        new CategoryResponseDto(await db.Categories.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"Category {id} no encontrada" }));

    public async Task<CategoryResponseDto> CreateCategory(CreateCategoryDto dto)
    {
        var e = new Category { Name = dto.Name, LastUpdate = DateTime.UtcNow };
        db.Categories.Add(e); await db.SaveChangesAsync();
        return new CategoryResponseDto(e);
    }

    public async Task<CategoryResponseDto> UpdateCategory(byte id, UpdateCategoryDto dto)
    {
        var e = await db.Categories.FindAsync(id) ?? throw new HttpException(404, new { message = $"Category {id} no encontrada" });
        if (dto.Name != null) e.Name = dto.Name;
        e.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return new CategoryResponseDto(e);
    }

    public async Task<bool> DeleteCategory(byte id)
    {
        var e = await db.Categories.FindAsync(id) ?? throw new HttpException(404, new { message = $"Category {id} no encontrada" });
        db.Categories.Remove(e); await db.SaveChangesAsync(); return true;
    }

    // ── Language ───────────────────────────────────────────────────────────
    public async Task<List<LanguageResponseDto>> FindAllLanguages() =>
        await db.Languages.Select(l => new LanguageResponseDto(l)).ToListAsync();

    public async Task<LanguageResponseDto> FindLanguageById(byte id) =>
        new LanguageResponseDto(await db.Languages.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"Language {id} no encontrado" }));

    public async Task<LanguageResponseDto> CreateLanguage(CreateLanguageDto dto)
    {
        var e = new Language { Name = dto.Name, LastUpdate = DateTime.UtcNow };
        db.Languages.Add(e); await db.SaveChangesAsync();
        return new LanguageResponseDto(e);
    }

    public async Task<LanguageResponseDto> UpdateLanguage(byte id, UpdateLanguageDto dto)
    {
        var e = await db.Languages.FindAsync(id) ?? throw new HttpException(404, new { message = $"Language {id} no encontrado" });
        if (dto.Name != null) e.Name = dto.Name;
        e.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return new LanguageResponseDto(e);
    }

    public async Task<bool> DeleteLanguage(byte id)
    {
        var e = await db.Languages.FindAsync(id) ?? throw new HttpException(404, new { message = $"Language {id} no encontrado" });
        db.Languages.Remove(e); await db.SaveChangesAsync(); return true;
    }

    // ── Film ───────────────────────────────────────────────────────────────
    public async Task<List<FilmResponseDto>> FindAllFilms() =>
        await db.Films.Include(f => f.Language).Select(f => new FilmResponseDto(f)).ToListAsync();

    public async Task<FilmResponseDto> FindFilmById(short id)
    {
        var f = await db.Films.Include(f => f.Language).FirstOrDefaultAsync(f => f.Id == id)
            ?? throw new HttpException(404, new { message = $"Film {id} no encontrado" });
        return new FilmResponseDto(f);
    }

    public async Task<FilmResponseDto> CreateFilm(CreateFilmDto dto)
    {
        var e = new Film
        {
            Title = dto.Title, Description = dto.Description, ReleaseYear = dto.ReleaseYear,
            LanguageId = dto.LanguageId, OriginalLanguageId = dto.OriginalLanguageId,
            RentalDuration = dto.RentalDuration, RentalRate = dto.RentalRate,
            Length = dto.Length, ReplacementCost = dto.ReplacementCost,
            Rating = dto.Rating, SpecialFeatures = dto.SpecialFeatures, LastUpdate = DateTime.UtcNow
        };
        db.Films.Add(e); await db.SaveChangesAsync();
        return await FindFilmById(e.Id);
    }

    public async Task<FilmResponseDto> UpdateFilm(short id, UpdateFilmDto dto)
    {
        var e = await db.Films.FindAsync(id) ?? throw new HttpException(404, new { message = $"Film {id} no encontrado" });
        if (dto.Title != null) e.Title = dto.Title;
        if (dto.Description != null) e.Description = dto.Description;
        if (dto.ReleaseYear.HasValue) e.ReleaseYear = dto.ReleaseYear;
        if (dto.LanguageId.HasValue) e.LanguageId = dto.LanguageId.Value;
        if (dto.RentalDuration.HasValue) e.RentalDuration = dto.RentalDuration.Value;
        if (dto.RentalRate.HasValue) e.RentalRate = dto.RentalRate.Value;
        if (dto.Length.HasValue) e.Length = dto.Length;
        if (dto.ReplacementCost.HasValue) e.ReplacementCost = dto.ReplacementCost.Value;
        if (dto.Rating != null) e.Rating = dto.Rating;
        if (dto.SpecialFeatures != null) e.SpecialFeatures = dto.SpecialFeatures;
        e.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return await FindFilmById(id);
    }

    public async Task<bool> DeleteFilm(short id)
    {
        var e = await db.Films.FindAsync(id) ?? throw new HttpException(404, new { message = $"Film {id} no encontrado" });
        db.Films.Remove(e); await db.SaveChangesAsync(); return true;
    }

    // ── Inventory ──────────────────────────────────────────────────────────
    public async Task<List<InventoryResponseDto>> FindAllInventories() =>
        await db.Inventories.Include(i => i.Film).ThenInclude(f => f!.Language)
            .Select(i => new InventoryResponseDto(i)).ToListAsync();

    public async Task<InventoryResponseDto> FindInventoryById(int id)
    {
        var i = await db.Inventories.Include(i => i.Film).ThenInclude(f => f!.Language)
            .FirstOrDefaultAsync(i => i.Id == id)
            ?? throw new HttpException(404, new { message = $"Inventory {id} no encontrado" });
        return new InventoryResponseDto(i);
    }

    public async Task<InventoryResponseDto> CreateInventory(CreateInventoryDto dto)
    {
        var e = new Inventory { FilmId = dto.FilmId, StoreId = dto.StoreId, LastUpdate = DateTime.UtcNow };
        db.Inventories.Add(e); await db.SaveChangesAsync();
        return await FindInventoryById(e.Id);
    }

    public async Task<InventoryResponseDto> UpdateInventory(int id, UpdateInventoryDto dto)
    {
        var e = await db.Inventories.FindAsync(id) ?? throw new HttpException(404, new { message = $"Inventory {id} no encontrado" });
        if (dto.FilmId.HasValue) e.FilmId = dto.FilmId.Value;
        if (dto.StoreId.HasValue) e.StoreId = dto.StoreId.Value;
        e.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return await FindInventoryById(id);
    }

    public async Task<bool> DeleteInventory(int id)
    {
        var e = await db.Inventories.FindAsync(id) ?? throw new HttpException(404, new { message = $"Inventory {id} no encontrado" });
        db.Inventories.Remove(e); await db.SaveChangesAsync(); return true;
    }
}
