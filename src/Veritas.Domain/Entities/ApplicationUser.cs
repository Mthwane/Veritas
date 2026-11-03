using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace Veritas.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string DisplayName { get; set; } = null!;
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public ICollection<RuleSetVersion> CreatedRuleSetVersions { get; set; } = new List<RuleSetVersion>();
        public ICollection<RuleSetVersion> ActivatedRuleSetVersions { get; set; } = new List<RuleSetVersion>();
        public ICollection<LoadBatch> UploadedBatches { get; set; } = new List<LoadBatch>();
        public ICollection<ProcessingRun> TriggeredRuns { get; set; } = new List<ProcessingRun>();
        public ICollection<QuarantineItem> AssignedQuarantineItems { get; set; } = new List<QuarantineItem>();
        public ICollection<QuarantineItem> ResolvedQuarantineItems { get; set; } = new List<QuarantineItem>();
        public ICollection<ReviewAction> ReviewActions { get; set; } = new List<ReviewAction>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }
}
