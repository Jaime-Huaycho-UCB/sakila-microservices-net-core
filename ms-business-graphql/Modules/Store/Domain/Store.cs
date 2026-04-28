using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MsBusinessGraphql.Domain;

[Table("store")]
public class Store
{
    [Key] [Column("store_id")] public byte Id { get; set; }
    [Column("manager_staff_id")] public byte ManagerStaffId { get; set; }
    [Column("address_id")] public short AddressId { get; set; }
    [Column("last_update")] public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
