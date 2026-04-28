using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MsBusinessGraphql.Domain;

[Table("staff")]
public class Staff
{
    [Key] [Column("staff_id")] public byte Id { get; set; }
    [Column("first_name")] public string FirstName { get; set; } = null!;
    [Column("last_name")] public string LastName { get; set; } = null!;
    [Column("address_id")] public short AddressId { get; set; }
    [Column("email")] public string? Email { get; set; }
    [Column("store_id")] public byte StoreId { get; set; }
    [Column("active")] public bool Active { get; set; } = true;
    [Column("username")] public string Username { get; set; } = null!;
    [Column("password")] public string? Password { get; set; }
    [Column("last_update")] public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
