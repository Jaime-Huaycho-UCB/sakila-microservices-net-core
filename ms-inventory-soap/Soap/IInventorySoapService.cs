using System.ServiceModel;
using MsInventorySoap.Modules.Actor.Application.DTOs;
using MsInventorySoap.Modules.Category.Application.DTOs;
using MsInventorySoap.Modules.Language.Application.DTOs;
using MsInventorySoap.Modules.Film.Application.DTOs;
using MsInventorySoap.Modules.Inventory.Application.DTOs;

namespace MsInventorySoap.Soap;

[ServiceContract]
public interface IInventorySoapService
{
    // ── Actor ──────────────────────────────────────────────────────────────
    [OperationContract] Task<List<ActorResponseDto>> FindAllActors();
    [OperationContract] Task<ActorResponseDto> FindActorById(short id);
    [OperationContract] Task<ActorResponseDto> CreateActor(CreateActorDto dto);
    [OperationContract] Task<ActorResponseDto> UpdateActor(short id, UpdateActorDto dto);
    [OperationContract] Task<bool> DeleteActor(short id);

    // ── Category ───────────────────────────────────────────────────────────
    [OperationContract] Task<List<CategoryResponseDto>> FindAllCategories();
    [OperationContract] Task<CategoryResponseDto> FindCategoryById(byte id);
    [OperationContract] Task<CategoryResponseDto> CreateCategory(CreateCategoryDto dto);
    [OperationContract] Task<CategoryResponseDto> UpdateCategory(byte id, UpdateCategoryDto dto);
    [OperationContract] Task<bool> DeleteCategory(byte id);

    // ── Language ───────────────────────────────────────────────────────────
    [OperationContract] Task<List<LanguageResponseDto>> FindAllLanguages();
    [OperationContract] Task<LanguageResponseDto> FindLanguageById(byte id);
    [OperationContract] Task<LanguageResponseDto> CreateLanguage(CreateLanguageDto dto);
    [OperationContract] Task<LanguageResponseDto> UpdateLanguage(byte id, UpdateLanguageDto dto);
    [OperationContract] Task<bool> DeleteLanguage(byte id);

    // ── Film ───────────────────────────────────────────────────────────────
    [OperationContract] Task<List<FilmResponseDto>> FindAllFilms();
    [OperationContract] Task<FilmResponseDto> FindFilmById(short id);
    [OperationContract] Task<FilmResponseDto> CreateFilm(CreateFilmDto dto);
    [OperationContract] Task<FilmResponseDto> UpdateFilm(short id, UpdateFilmDto dto);
    [OperationContract] Task<bool> DeleteFilm(short id);

    // ── Inventory ──────────────────────────────────────────────────────────
    [OperationContract] Task<List<InventoryResponseDto>> FindAllInventories();
    [OperationContract] Task<InventoryResponseDto> FindInventoryById(int id);
    [OperationContract] Task<InventoryResponseDto> CreateInventory(CreateInventoryDto dto);
    [OperationContract] Task<InventoryResponseDto> UpdateInventory(int id, UpdateInventoryDto dto);
    [OperationContract] Task<bool> DeleteInventory(int id);
}
