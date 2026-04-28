using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MsInventorySoap.Domain;

[Table("actor")]
public class Actor
{
    [Key] [Column("actor_id")] public short Id { get; set; }
    [Column("first_name")] public string FirstName { get; set; } = null!;
    [Column("last_name")] public string LastName { get; set; } = null!;
    [Column("last_update")] public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
