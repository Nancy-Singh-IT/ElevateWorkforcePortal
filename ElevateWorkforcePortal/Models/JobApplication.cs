using System;
using System.ComponentModel.DataAnnotations;

namespace ElevateWorkforcePortal.Models
{
    public class JobApplication
    {
        public int JobApplicationId { get; set; }

        [Required]
        public int JobId { get; set; }

        public Job? Job { get; set; }

        public string ApplicantId { get; set; }

        public ApplicationUser? Applicant { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        [Required]
        public string CoverLetter { get; set; }

        public DateTime AppliedDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending";

        public string? ResumePath { get; set; }


        public ICollection<ApplicationStatusAudit>? ApplicationStatusAudits { get; set; }




    }

}
