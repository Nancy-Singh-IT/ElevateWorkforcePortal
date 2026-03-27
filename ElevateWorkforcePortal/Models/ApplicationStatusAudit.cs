namespace ElevateWorkforcePortal.Models
{
    public class ApplicationStatusAudit
    {
        public int ApplicationStatusAuditId { get; set; }

        public int JobApplicationId { get; set; }
        public JobApplication JobApplication { get; set; }

        public string OldStatus { get; set; }
        public string NewStatus { get; set; }

        public string ChangedByUserId { get; set; }
        public ApplicationUser ChangedByUser { get; set; }

        public DateTime ChangedOn { get; set; }
    }

}
