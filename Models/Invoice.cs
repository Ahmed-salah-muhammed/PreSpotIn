using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace preSpotIn.Models
{
    public class Invoice
    {
        
        public int Id { get; set; }

        [Required]
        [Display(Name = "Invoice Number")]
        public string InvoiceNumber { get; set; }

        [Required]
        [Display(Name = "Net Amount")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Taxes & Fees")]
        public decimal Tax { get; set; }

        [Required]
        [Display(Name = "Issue Date")]
        public DateTime IssuedDate { get; set; }

        [Required]
        [Display(Name = "Payment Status")]
        public bool IsPaid { get; set; }

        [Required]
        public int BookingId { get; set; }

        [ForeignKey("BookingId")]
        public Booking Booking { get; set; }
    }
}
