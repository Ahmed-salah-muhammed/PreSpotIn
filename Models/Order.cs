using preSpotIn.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace preSpotIn.Models
{
    public class Order
    {
        
        public int Id { get; set; }

        [Required]
        [Display(Name = "Order Total Price")]
        public decimal TotalPrice { get; set; }

        [Required]
        [Display(Name = "Order Status")]
        public OrderStatus Status { get; set; } // Enum

        [Required]
        [Display(Name = "Order Date & Time")]
        public DateTime OrderDate { get; set; }

        [Required]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [Required]
        public int BookingId { get; set; }

        [ForeignKey("BookingId")]
        public Booking Booking { get; set; }

        // Navigation Properties
        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
