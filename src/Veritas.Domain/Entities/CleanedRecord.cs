using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    public class CleanedRecord
    {
        public long Id { get; set; }
        public long StagingRecordId { get; set; }
        public long ProcessingRunId { get; set; }
        public int RuleSetVersionId { get; set; }
        public long? DuplicateOfId { get; set; }
        public string Status { get; set; } = null!;
        public string? FullName { get; set; }
        public string? IdNumber { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? City { get; set; }
        public DateTime CleanedAt { get; set; }

        // Navigation Properties
        public StagingRecord StagingRecord { get; set; } = null!;
        public ProcessingRun ProcessingRun { get; set; } = null!;
        public CleanedRecord? DuplicateOf { get; set; }
        public ICollection<CleanedRecord> Duplicates { get; set; } = new List<CleanedRecord>();
        public ICollection<RuleApplication> RuleApplications { get; set; } = new List<RuleApplication>();
        public QuarantineItem? QuarantineItem { get; set; }
        public ICollection<DimCustomer> Customers { get; set; } = new List<DimCustomer>();
        public ICollection<FactCustomerActivity> CustomerActivities { get; set; } = new List<FactCustomerActivity>();

    }
}
