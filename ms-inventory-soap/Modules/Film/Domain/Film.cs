using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MsInventorySoap.Domain;

[Table("film")]
public class Film
{
    [Key] [Column("film_id")] public short Id { get; set; }
    [Column("title")] public string Title { get; set; } = null!;
    [Column("description")] public string? Description { get; set; }
    [Column("release_year")] public short? ReleaseYear { get; set; }
    [Column("language_id")] public byte LanguageId { get; set; }
    [ForeignKey(nameof(LanguageId))] public Language? Language { get; set; }
    [Column("original_language_id")] public byte? OriginalLanguageId { get; set; }
    [Column("rental_duration")] public byte RentalDuration { get; set; } = 3;
    [Column("rental_rate")] public decimal RentalRate { get; set; } = 4.99m;
    [Column("length")] public short? Length { get; set; }
    [Column("replacement_cost")] public decimal ReplacementCost { get; set; } = 19.99m;
    [Column("rating")] public string Rating { get; set; } = "G";
    [Column("special_features")] public string? SpecialFeatures { get; set; }
    [Column("last_update")] public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
