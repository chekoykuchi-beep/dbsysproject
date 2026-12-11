using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PawsAndPulseMedicalCare.Models;

[Table("profiles")]
public class Profile : BaseModel
{
    [PrimaryKey("user_id", false)]
    public Guid UserId { get; set; }

    [Column("full_name")]
    public string FullName { get; set; } = string.Empty;

    [Column("role")]
    public string Role { get; set; } = "user";
}