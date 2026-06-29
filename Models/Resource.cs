using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using preSpotIn.Enums;


namespace preSpotIn.Models
{

    public class Resource
    {

        
        public int Id { get; set; }

        [Required(ErrorMessage = "Resource Name or Number is required.")]
        [StringLength(100, ErrorMessage = "Resource Name cannot exceed 100 characters.")]
        [Display(Name = "Resource Name (Chair/Desk/Room)")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Resource Type is required.")]
        [Display(Name = "Resource Type")]
        public ResourceType Type { get; set; } // Enum

        [Required(ErrorMessage = "Price per hour is required.")]
        [Range(0, 10000, ErrorMessage = "Price must be a realistic value between 0 and 10000.")]
        [Display(Name = "Price Per Hour")]
        public decimal PricePerHour { get; set; }

        [Required(ErrorMessage = "Price per day is required.")]
        [Range(0, 50000, ErrorMessage = "Price must be a positive value.")]
        [Display(Name = "Price Per Day")]
        public decimal PricePerDay { get; set; }

        [Required(ErrorMessage = "Price per month is required.")]
        [Range(0, 500000, ErrorMessage = "Price must be a positive value.")]
        [Display(Name = "Price Per Month (Dedicated)")]
        public decimal PricePerMonth { get; set; }

        [Required(ErrorMessage = "Coordinate X is required for map rendering.")]
        [Display(Name = "Canvas Coordinate X")]
        public double CoordinateX { get; set; }

        [Required(ErrorMessage = "Coordinate Y is required for map rendering.")]
        [Display(Name = "Canvas Coordinate Y")]
        public double CoordinateY { get; set; }

        [Required]
        [Display(Name = "Availability Status")]
        public bool IsAvailable { get; set; }

        [Required]
        public int WorkspaceId { get; set; }

        [ForeignKey("WorkspaceId")]
        public Workspace Workspace { get; set; }

        // Navigation Properties
        public ICollection<Booking> Bookings { get; set; }
        }
    }
