using System.ComponentModel.DataAnnotations;

namespace DisasterRelief.Models
{
    public enum DisasterType
    {
        Earthquake,
        Flood,
        Hurricane,
        Wildfire,
        Tornado,
        Tsunami,
        Drought,
        Other
    }

    public enum SeverityLevel
    {
        Low,
        Medium,
        High,
        Critical
    }

    public class IncidentReport
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [Required]
        public DisasterType DisasterType { get; set; }

        [Required]
        public SeverityLevel Severity { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        public DateTime IncidentDate { get; set; }
        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;

        public int? EstimatedAffected { get; set; }
        public string? ImmediateNeeds { get; set; }
        public string? ContactInfo { get; set; }

        public bool IsVerified { get; set; } = false;
        public bool IsActive { get; set; } = true;
    }
}