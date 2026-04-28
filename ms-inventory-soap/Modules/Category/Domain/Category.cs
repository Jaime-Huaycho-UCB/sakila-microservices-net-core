using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MsInventorySoap.Domain;

[Table("category")]
public class Category
{
    [Key] [Column("category_id")] public byte Id { get; set; }
    [Column("name")] public string Name { get; set; } = null!;
    [Column("last_update")] public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
