using System.ComponentModel.DataAnnotations;

namespace DisasterRelief.Models
{
    public enum DonationType
    {
        Food,
        Clothing,
        MedicalSupplies,
        Money,
        Other
    }

    public enum DonationStatus
    {
        Pending,
        Approved,
        InTransit,
        Delivered,
        Cancelled
    }

    public class Donation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [Required]
        public DonationType Type { get; set; }

        [Required]
        [StringLength(200)]
        public string ItemName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public int Quantity { get; set; }

        public string? Unit { get; set; } // kg, pieces, boxes, etc.

        [Required]
        public string Destination { get; set; } = string.Empty;

        public DateTime DonationDate { get; set; } = DateTime.UtcNow;
        public DateTime? EstimatedDelivery { get; set; }

        public DonationStatus Status { get; set; } = DonationStatus.Pending;

        public string? SpecialInstructions { get; set; }
        public bool IsUrgent { get; set; } = false;
    }
}