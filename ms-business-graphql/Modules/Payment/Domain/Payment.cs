using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MsBusinessGraphql.Domain;

[Table("payment")]
public class Payment
{
    [Key] [Column("payment_id")] public short Id { get; set; }
    [Column("customer_id")] public short CustomerId { get; set; }
    [Column("staff_id")] public byte StaffId { get; set; }
    [Column("rental_id")] public int? RentalId { get; set; }
    [Column("amount")] public decimal Amount { get; set; }
    [Column("payment_date")] public DateTime PaymentDate { get; set; }
    [Column("last_update")] public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
