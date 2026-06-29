using preSpotIn.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace preSpotIn.Models
{
    public class Booking
    {
        
        public int Id { get; set; }

        [Required(ErrorMessage = "Booking Type is required.")]
        [Display(Name = "Booking Type")]
        public BookingType BookingType { get; set; } // Enum

        [Required(ErrorMessage = "Start Time is required.")]
        [Display(Name = "Start Date & Time")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "End Time is required.")]
        [Display(Name = "End Date & Time")]
        public DateTime EndTime { get; set; }

        [Display(Name = "Actual Check-In Time")]
        public DateTime? ActualCheckIn { get; set; } // Nullable

        [Display(Name = "Actual Check-Out Time")]
        public DateTime? ActualCheckOut { get; set; } // Nullable

        [Required]
        [Display(Name = "Booking Status")]
        public BookingStatus Status { get; set; } // Enum

        [Required]
        [Display(Name = "Total Price")]
        public decimal TotalPrice { get; set; }

        [Required]
        [Display(Name = "QR Code Token")]
        public string QRCodeToken { get; set; }

        [Required]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [Required]
        public int ResourceId { get; set; }

        [ForeignKey("ResourceId")]
        public Resource Resource { get; set; }

        // Navigation Properties
        public Invoice Invoice { get; set; } // One-to-One
        public ICollection<Order> Orders { get; set; }
        public ICollection<WalletTransaction> WalletTransactions { get; set; }
    }
}
