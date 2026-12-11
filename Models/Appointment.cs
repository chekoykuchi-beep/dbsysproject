using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PawsAndPulseMedicalCare.Models;

[Table("appointments")]
public class Appointment : BaseModel
{
    [PrimaryKey("appointment_id", false)]
    public long AppointmentId { get; set; }

    [Column("pet_id")]
    public long PetId { get; set; }

    [Column("vet_id")]
    public long? VetId { get; set; }

    [Column("service_id")]
    public long ServiceId { get; set; }

    [Column("appointment_date")]
    public DateTime AppointmentDate { get; set; }

    [Column("status")]
    public string Status { get; set; } = "Pending";

    [Column("reason")]
    public string Reason { get; set; } = string.Empty;

    [Column("admin_notes")]
    public string? AdminNotes { get; set; }

    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public DateTime UpdatedAt { get; set; }
}