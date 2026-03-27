using System.ComponentModel.DataAnnotations;

namespace ElevateWorkforcePortal.Models
{
    public class Company
    {
        public int CompanyId { get; set; }

        [Required]
        [StringLength(150)]
        public string CompanyName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(450)]
        public string UserId { get; set; }

        public ApplicationUser User { get; set; }
    }
}
