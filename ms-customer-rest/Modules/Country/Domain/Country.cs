using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MsCustomerRest.Domain;

[Table("country")]
public class Country
{
    [Key]
    [Column("country_id")]
    public short Id { get; set; }

    [Column("country")]
    public string Name { get; set; } = null!;

    [Column("last_update")]
    public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
}
