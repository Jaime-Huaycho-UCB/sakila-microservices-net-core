using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MsInventorySoap.Domain;

[Table("language")]
public class Language
{
    [Key] [Column("language_id")] public byte Id { get; set; }
    [Column("name")] public string Name { get; set; } = null!;
    [Column("last_update")] public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
