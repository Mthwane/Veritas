using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Domain.Entities
{

    public class RuleSetVersion
    {
        public int Id { get; set; }
        public int RuleSetId { get; set; }
        public int SourceSystemId { get; set; }
        public int VersionNumber { get; set; }
        public string Status { get; set; } = null!; // Draft, Active, Retired
        public string CreatedBy { get; set; } = null!;
        public string? ActivatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ActivatedAt { get; set; }
        public DateTime? RetiredAt { get; set; }
        public byte[]? ContentHash { get; set; }

        // Navigation Properties
        public RuleSet RuleSet { get; set; } = null!;
        public ApplicationUser CreatedByUser { get; set; } = null!;
        public ApplicationUser? ActivatedByUser { get; set; }
        public ICollection<CleaningRule> CleaningRules { get; set; } = new List<CleaningRule>();
        public ICollection<CategoryMapping> CategoryMappings { get; set; } = new List<CategoryMapping>();
        public ICollection<ProcessingRun> ProcessingRuns { get; set; } = new List<ProcessingRun>();
    }
}
