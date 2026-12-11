using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PawsAndPulseMedicalCare.Models;

[Table("pets")]
public class Pet : BaseModel
{
    [PrimaryKey("pet_id", false)]
    public long PetId { get; set; }

    [Column("owner_id")]
    public long OwnerId { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("species")]
    public string Species { get; set; } = string.Empty;

    [Column("breed")]
    public string Breed { get; set; } = string.Empty;

    [Column("sex")]
    public string Sex { get; set; } = "Unknown";

    [Column("birth_date")]
    public DateTime BirthDate { get; set; }

    [Column("weight_kg")]
    public decimal WeightKg { get; set; }
}