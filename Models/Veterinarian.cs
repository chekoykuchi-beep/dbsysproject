using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PawsAndPulseMedicalCare.Models;

[Table("veterinarians")]
public class Veterinarian : BaseModel
{
    [PrimaryKey("vet_id", false)]
    public long VetId { get; set; }

    [Column("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [Column("last_name")]
    public string LastName { get; set; } = string.Empty;

    [Column("specialization")]
    public string Specialization { get; set; } = string.Empty;

    [Column("license_no")]
    public string LicenseNo { get; set; } = string.Empty;

    [Column("phone")]
    public string Phone { get; set; } = string.Empty;

    [Column("user_id")]
    public Guid? UserId { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
}