using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PawsAndPulseMedicalCare.Models;

[Table("requests")]
public class Request : BaseModel
{
    [PrimaryKey("request_id", false)]
    public long RequestId { get; set; }

    [Column("owner_id")]
    public long OwnerId { get; set; }

    [Column("pet_id")]
    public long? PetId { get; set; }

    [Column("request_type")]
    public string RequestType { get; set; } = "Other";

    [Column("details")]
    public string Details { get; set; } = string.Empty;

    [Column("status")]
    public string Status { get; set; } = "Pending";

    [Column("admin_response")]
    public string? AdminResponse { get; set; }

    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public DateTime CreatedAt { get; set; }

    [Column("responded_at")]
    public DateTime? RespondedAt { get; set; }

    [Column("responded_by")]
    public Guid? RespondedBy { get; set; }
}