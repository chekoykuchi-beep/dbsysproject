using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PawsAndPulseMedicalCare.Models;

[Table("services")]
public class Service : BaseModel
{
    [PrimaryKey("service_id", false)]
    public long ServiceId { get; set; }

    [Column("service_name")]
    public string ServiceName { get; set; } = string.Empty;

    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [Column("price")]
    public decimal Price { get; set; }
}