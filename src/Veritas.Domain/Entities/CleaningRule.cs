using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    public class CleaningRule
    {

        public int Id { get; set; }
        public int RuleSetVersionId { get; set; }
        public string TargetField { get; set; } = null!;
        public string RuleType { get; set; } = null!;
        public string? Pattern { get; set; }
        public string? Replacement { get; set; }
        public string Severity { get; set; } = null!;
        public int ExecutionOrder { get; set; }
        public bool IsEnabled { get; set; }

        // Navigation Properties
        public RuleSetVersion RuleSetVersion { get; set; } = null!;
        public ICollection<RuleApplication> RuleApplications { get; set; } = new List<RuleApplication>();
        public ICollection<QuarantineFailure> QuarantineFailures { get; set; } = new List<QuarantineFailure>();
    }
}
