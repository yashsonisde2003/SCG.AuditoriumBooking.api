
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCG.AuditoriumBooking.api.Domain.Entities
{
    [Table("AuditoriumRequests", Schema = "dbo")]
    public class AuditoriumRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RequestId { get; set; }

        [Required]
        [StringLength(150)]
        public string AdminName { get; set; } = "";

        [Required]
        [StringLength(256)]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        [StringLength(20)]
        public string ContactNumber { get; set; } = "";


        [StringLength(500)]
        public string? PasswordHash { get; set; }

        [Required]
        [StringLength(150)]
        public string AuditoriumName { get; set; } = "";

        [StringLength(250)]
        public string? Location { get; set; }

        public int? Capacity { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        [Required]
        [Column(TypeName = "datetime2")]
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public int? ReviewedByUserId { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? ReviewedAt { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        [ForeignKey(nameof(ReviewedByUserId))]
        public virtual User? Reviewer { get; set; }
    }
}
