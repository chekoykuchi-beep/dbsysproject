using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PawsAndPulseMedicalCare.Models;

[Table("owners")]
public class Owner : BaseModel
{
    [PrimaryKey("owner_id", false)]
    public long OwnerId { get; set; }

    [Column("user_id")]
    public Guid? UserId { get; set; }

    [Column("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [Column("last_name")]
    public string LastName { get; set; } = string.Empty;

    [Column("phone")]
    public string Phone { get; set; } = string.Empty;

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("address")]
    public string Address { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}".Trim();
}