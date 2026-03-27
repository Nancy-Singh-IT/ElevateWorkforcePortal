using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ElevateWorkforcePortal.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? RoleType { get; set; }
        public ICollection<JobApplication> JobApplications { get; set; }
        public string? ResumePath { get; set; }

        public string? PhoneNumber { get; set; }
        public string? Skills { get; set; }
        public string? Bio { get; set; }
        public string? ProfileImagePath { get; set; }


    }
}
