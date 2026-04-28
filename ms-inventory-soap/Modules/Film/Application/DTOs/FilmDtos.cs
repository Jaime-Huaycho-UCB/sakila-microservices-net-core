using FilmEntity = MsInventorySoap.Domain.Film;
using MsInventorySoap.Modules.Language.Application.DTOs;

namespace MsInventorySoap.Modules.Film.Application.DTOs;

public class CreateFilmDto
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public short? ReleaseYear { get; set; }
    public byte LanguageId { get; set; }
    public byte? OriginalLanguageId { get; set; }
    public byte RentalDuration { get; set; } = 3;
    public decimal RentalRate { get; set; } = 4.99m;
    public short? Length { get; set; }
    public decimal ReplacementCost { get; set; } = 19.99m;
    public string Rating { get; set; } = "G";
    public string? SpecialFeatures { get; set; }
}

public class UpdateFilmDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public short? ReleaseYear { get; set; }
    public byte? LanguageId { get; set; }
    public byte? OriginalLanguageId { get; set; }
    public byte? RentalDuration { get; set; }
    public decimal? RentalRate { get; set; }
    public short? Length { get; set; }
    public decimal? ReplacementCost { get; set; }
    public string? Rating { get; set; }
    public string? SpecialFeatures { get; set; }
}

public class FilmResponseDto
{
    public short Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public short? ReleaseYear { get; set; }
    public byte LanguageId { get; set; }
    public LanguageResponseDto? Language { get; set; }
    public byte? OriginalLanguageId { get; set; }
    public byte RentalDuration { get; set; }
    public decimal RentalRate { get; set; }
    public short? Length { get; set; }
    public decimal ReplacementCost { get; set; }
    public string Rating { get; set; } = null!;
    public string? SpecialFeatures { get; set; }
    public DateTime LastUpdate { get; set; }

    public FilmResponseDto() { }
    public FilmResponseDto(FilmEntity f)
    {
        Id = f.Id; Title = f.Title; Description = f.Description; ReleaseYear = f.ReleaseYear;
        LanguageId = f.LanguageId; OriginalLanguageId = f.OriginalLanguageId;
        RentalDuration = f.RentalDuration; RentalRate = f.RentalRate; Length = f.Length;
        ReplacementCost = f.ReplacementCost; Rating = f.Rating; SpecialFeatures = f.SpecialFeatures;
        LastUpdate = f.LastUpdate;
        if (f.Language != null) Language = new LanguageResponseDto(f.Language);
    }
}
