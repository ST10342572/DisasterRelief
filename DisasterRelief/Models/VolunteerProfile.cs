using System.ComponentModel.DataAnnotations;

namespace DisasterRelief.Models
{
    public enum VolunteerStatus
    {
        Available,
        Assigned,
        Unavailable
    }

    public class VolunteerProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [Required]
        public string Skills { get; set; } = string.Empty; // Comma-separated skills

        public string? Availability { get; set; } // Weekly availability
        public string? EmergencyContact { get; set; }
        public string? MedicalConditions { get; set; }

        [Required]
        public VolunteerStatus Status { get; set; } = VolunteerStatus.Available;

        public DateTime JoinedDate { get; set; } = DateTime.UtcNow;
        public int TotalHours { get; set; } = 0;

        // Navigation properties
        public List<VolunteerTask> Tasks { get; set; } = new();
    }

    public class VolunteerTask
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int VolunteerId { get; set; }
        public VolunteerProfile Volunteer { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int EstimatedHours { get; set; }
        public int ActualHours { get; set; }

        public string? Status { get; set; } = "Assigned"; // Assigned, InProgress, Completed, Cancelled

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }

        public string? Notes { get; set; }
    }
}