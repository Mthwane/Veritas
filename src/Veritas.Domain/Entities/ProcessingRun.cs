using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Domain.Entities
{

    public class ProcessingRun
    {
        public long Id { get; set; }
        public long BatchId { get; set; }
        public int SourceSystemId { get; set; }
        public int RuleSetVersionId { get; set; }
        public string? TriggeredBy { get; set; }
        public short AttemptNo { get; set; }
        public string Status { get; set; } = null!;
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int? RowsClean { get; set; }
        public int? RowsRepaired { get; set; }
        public int? RowsQuarantined { get; set; }
        public int? RowsRejected { get; set; }
        public byte[] RowVersion { get; set; } = null!;

        // Navigation Properties
        public LoadBatch Batch { get; set; } = null!;
        public RuleSetVersion RuleSetVersion { get; set; } = null!;
        public ApplicationUser? TriggeredByUser { get; set; }
        public ICollection<BatchStageRun> StageRuns { get; set; } = new List<BatchStageRun>();
        public ICollection<QualityMetric> QualityMetrics { get; set; } = new List<QualityMetric>();
        public ICollection<CleanedRecord> CleanedRecords { get; set; } = new List<CleanedRecord>();
    }
}
