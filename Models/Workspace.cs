using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace preSpotIn.Models
{

    public class Workspace
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Workspace or Branch Name is required.")]
        [StringLength(100, ErrorMessage = "Workspace Name cannot exceed 100 characters.")]
        [Display(Name = "Workspace Name (Branch)")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        [Display(Name = "Description & Address")]
        public string Description { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [ForeignKey("CompanyId")]
        public Company Company { get; set; }

        // Navigation Properties
        public ICollection<Resource> Resources { get; set; }
    }
}
