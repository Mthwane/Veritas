using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    public class QualityMetric
    {
        public long Id { get; set; }
        public long ProcessingRunId { get; set; }
        public long? StageRunId { get; set; }
        public string MetricName { get; set; } = null!;
        public decimal Value { get; set; }
        public decimal ThresholdValue { get; set; }
        public string ComparisonOperator { get; set; } = null!; // >=, <=, >, <, =
        public string? Unit { get; set; }
        public bool Passed { get; set; }
        public DateTime MeasuredAt { get; set; }

        // Navigation Properties
        public ProcessingRun ProcessingRun { get; set; } = null!;
        public BatchStageRun? StageRun { get; set; }
    }
}
