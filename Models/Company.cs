using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace preSpotIn.Models
{

    public class Company
    {
        
        public int Id { get; set; }

        [Required(ErrorMessage = "Company/Brand Name is required.")]
        [StringLength(100, ErrorMessage = "Company Name cannot exceed 100 characters.")]
        [Display(Name = "Company / Brand Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Tax or Commercial Registration Number is required.")]
        [StringLength(50, ErrorMessage = "Tax Number cannot exceed 50 characters.")]
        [Display(Name = "Tax / Registration Number")]
        public string TaxNumber { get; set; }

        [Required]
        [Display(Name = "Registration Date")]
        public DateTime CreatedAt { get; set; }

        [Required]
        public string OwnerId { get; set; }

        [ForeignKey("OwnerId")]
        public User Owner { get; set; }

        // Navigation Properties
        public ICollection<Workspace> Workspaces { get; set; }
    }
}
