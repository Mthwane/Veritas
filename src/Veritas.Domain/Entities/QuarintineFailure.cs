using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Domain.Entities
{

    public class QuarantineFailure
    {
        public long Id { get; set; }
        public long QuarantineItemId { get; set; }
        public int RuleSetVersionId { get; set; }
        public int? CleaningRuleId { get; set; }
        public long StageRunId { get; set; }
        public string? FieldName { get; set; }
        public string Reason { get; set; } = null!;
        public DateTime FailedAt { get; set; }

        // Navigation Properties
        public QuarantineItem QuarantineItem { get; set; } = null!;
        public CleaningRule? CleaningRule { get; set; }
        public BatchStageRun StageRun { get; set; } = null!;
        public ICollection<ReviewAction> ReviewActions { get; set; } = new List<ReviewAction>();
    }
}
