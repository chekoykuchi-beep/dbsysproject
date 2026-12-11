using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PawsAndPulseMedicalCare.Models;

[Table("vaccinations")]
public class Vaccination : BaseModel
{
    [PrimaryKey("vaccination_id", false)]
    public long VaccinationId { get; set; }

    [Column("pet_id")]
    public long PetId { get; set; }

    [Column("vet_id")]
    public long VetId { get; set; }

    [Column("vaccine_name")]
    public string VaccineName { get; set; } = string.Empty;

    [Column("date_given")]
    public DateTime DateGiven { get; set; }

    [Column("next_due_date")]
    public DateTime? NextDueDate { get; set; }
}