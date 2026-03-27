using ElevateWorkforcePortal.Models;
using System.ComponentModel.DataAnnotations;

namespace ElevateWorkforcePortal.Models
{
    public class Job
    {
        public int JobId { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required, StringLength(100)]
        public string Location { get; set; }

        public decimal Salary { get; set; }

        [Required]
        [StringLength(50)]
        public string JobType { get; set; } = string.Empty;


        public DateTime PostedDate { get; set; } = DateTime.Now;
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }

        public bool IsActive { get; set; } = true;


        // Link to logged-in user
        public string? CompanyId { get; set; }
        public ApplicationUser? Company { get; set; }
    }
}
