using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MsCustomerRest.Domain;

[Table("address")]
public class Address
{
    [Key]
    [Column("address_id")]
    public short Id { get; set; }

    [Column("address")]
    public string Street { get; set; } = null!;

    [Column("address2")]
    public string? Street2 { get; set; }

    [Column("district")]
    public string District { get; set; } = null!;

    [Column("city_id")]
    public short CityId { get; set; }

    [ForeignKey(nameof(CityId))]
    public City? City { get; set; }

    [Column("postal_code")]
    public string? PostalCode { get; set; }

    [Column("phone")]
    public string Phone { get; set; } = null!;

    [Column("last_update")]
    public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
