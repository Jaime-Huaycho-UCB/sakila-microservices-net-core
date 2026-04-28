using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MsCustomerRest.Domain;

[Table("city")]
public class City
{
    [Key]
    [Column("city_id")]
    public short Id { get; set; }

    [Column("city")]
    public string Name { get; set; } = null!;

    [Column("country_id")]
    public short CountryId { get; set; }

    [ForeignKey(nameof(CountryId))]
    public Country? Country { get; set; }

    [Column("last_update")]
    public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
