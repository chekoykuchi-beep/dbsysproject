using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PawsAndPulseMedicalCare.Models;

[Table("payments")]
public class Payment : BaseModel
{
    [PrimaryKey("payment_id", false)]
    public long PaymentId { get; set; }

    [Column("appointment_id")]
    public long AppointmentId { get; set; }

    [Column("amount")]
    public decimal Amount { get; set; }

    [Column("payment_method")]
    public string PaymentMethod { get; set; } = "Cash";

    [Column("payment_status")]
    public string PaymentStatus { get; set; } = "Unpaid";

    [Column("payment_date")]
    public DateTime? PaymentDate { get; set; }
}