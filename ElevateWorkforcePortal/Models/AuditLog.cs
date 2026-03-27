using System;

namespace ElevateWorkforcePortal.Models
{
    public class AuditLog
    {
        public int AuditLogId { get; set; }

        public string EntityName { get; set; }   // Job / JobApplication
        public string EntityId { get; set; }

        public string Action { get; set; }       // Created / Updated / Deleted

        public string OldValue { get; set; }
        public string NewValue { get; set; }

        public string ChangedBy { get; set; }

        public DateTime ChangedOn { get; set; }
    }

}
