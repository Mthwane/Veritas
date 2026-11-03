using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    public class BatchStageRun
    {
        public long Id { get; set; }
        public long ProcessingRunId { get; set; }
        public string Stage { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int? RowsIn { get; set; }
        public int? RowsOut { get; set; }
        public string? ErrorMessage { get; set; }

        // Navigation Properties
        public ProcessingRun ProcessingRun { get; set; } = null!;
        public ICollection<QualityMetric> QualityMetrics { get; set; } = new List<QualityMetric>();
        public ICollection<QuarantineFailure> QuarantineFailures { get; set; } = new List<QuarantineFailure>();
    }
}
