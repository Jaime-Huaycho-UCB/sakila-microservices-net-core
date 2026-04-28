using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MsInventorySoap.Domain;

[Table("inventory")]
public class Inventory
{
    [Key] [Column("inventory_id")] public int Id { get; set; }
    [Column("film_id")] public short FilmId { get; set; }
    [ForeignKey(nameof(FilmId))] public Film? Film { get; set; }
    [Column("store_id")] public byte StoreId { get; set; }
    [Column("last_update")] public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
