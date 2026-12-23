
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCG.AuditoriumBooking.api.Domain.Entities;

[Table("AuditoriumAvailabilities", Schema = "dbo")]
public class AuditoriumAvailability
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int AvailabilityId { get; set; }

    [Required]
    public int AuditoriumId { get; set; }

    [Required]
    [Column(TypeName = "date")]
    public DateOnly AvailabilityDate { get; set; }

    [StringLength(500)]
    public string? Remarks { get; set; }

    [Required]
    [Column(TypeName = "datetime2(0)")]
    public DateTime ModifiedAt { get; set; }

    [Required]
    public int ModifiedBy { get; set; }

    // Navigation properties
    [ForeignKey(nameof(AuditoriumId))]
    public virtual Auditorium Auditorium { get; set; } = null!;

    [ForeignKey(nameof(ModifiedBy))]
    public virtual User Modifier { get; set; } = null!;
}
