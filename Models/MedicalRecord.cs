using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PawsAndPulseMedicalCare.Models;

[Table("medical_records")]
public class MedicalRecord : BaseModel
{
    [PrimaryKey("record_id", false)]
    public long RecordId { get; set; }

    [Column("appointment_id")]
    public long AppointmentId { get; set; }

    [Column("diagnosis")]
    public string Diagnosis { get; set; } = string.Empty;

    [Column("treatment")]
    public string Treatment { get; set; } = string.Empty;

    [Column("prescription")]
    public string? Prescription { get; set; }

    [Column("notes")]
    public string? Notes { get; set; }
}