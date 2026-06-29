using System.ComponentModel.DataAnnotations;

namespace preSpotIn.Models
{
    public class MenuItem
    {
        
        public int Id { get; set; }

        [Required(ErrorMessage = "Item or Service name is required.")]
        [StringLength(150, ErrorMessage = "Item name is too long.")]
        [Display(Name = "Product / Service Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0, 5000, ErrorMessage = "Price must be a positive value.")]
        [Display(Name = "Item Price")]
        public decimal Price { get; set; }

        [Required]
        [Display(Name = "Is Available?")]
        public bool IsAvailable { get; set; }

        // Navigation Properties
        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
