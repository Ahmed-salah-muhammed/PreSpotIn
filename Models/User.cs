using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace preSpotIn.Models
{
    public class User //: Microsoft.AspNetCore.Identity.IdentityUser
    {
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(150, ErrorMessage = "Full Name cannot exceed 150 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Wallet Balance is required.")]
        [Range(0, 999999, ErrorMessage = "Wallet Balance must be a positive value.")]
        [Display(Name = "Wallet Balance")]
        public decimal WalletBalance { get; set; }

        [Required]
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; }

        // Navigation Properties
        public Company OwnedCompany { get; set; } // One-to-One (B2B Owner)
        public ICollection<Booking> Bookings { get; set; } // One-to-Many (B2C Client)
        public ICollection<WalletTransaction> WalletTransactions { get; set; }
        public ICollection<Order> Orders { get; set; }
    }
}
