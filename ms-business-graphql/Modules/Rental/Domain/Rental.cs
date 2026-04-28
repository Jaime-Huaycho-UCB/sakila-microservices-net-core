using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MsBusinessGraphql.Domain;

[Table("rental")]
public class Rental
{
    [Key] [Column("rental_id")] public int Id { get; set; }
    [Column("rental_date")] public DateTime RentalDate { get; set; }
    [Column("inventory_id")] public int InventoryId { get; set; }
    [Column("customer_id")] public short CustomerId { get; set; }
    [Column("return_date")] public DateTime? ReturnDate { get; set; }
    [Column("staff_id")] public byte StaffId { get; set; }
    [Column("last_update")] public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
