using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MsCustomerRest.Domain;

[Table("customer")]
public class Customer
{
    [Key]
    [Column("customer_id")]
    public short Id { get; set; }

    [Column("store_id")]
    public byte StoreId { get; set; } = 1;

    [Column("first_name")]
    public string FirstName { get; set; } = null!;

    [Column("last_name")]
    public string LastName { get; set; } = null!;

    [Column("email")]
    public string? Email { get; set; }

    [Column("address_id")]
    public short AddressId { get; set; }

    [ForeignKey(nameof(AddressId))]
    public Address? Address { get; set; }

    [Column("active")]
    public bool Active { get; set; } = true;

    [Column("create_date")]
    public DateTime CreateDate { get; set; } = DateTime.UtcNow;

    [Column("last_update")]
    public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
