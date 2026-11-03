using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    public class QuarantineItem
    {
        public long Id { get; set; }
        public long CleanedRecordId { get; set; }
        public int RuleSetVersionId { get; set; }
        public string Status { get; set; } = null!; // Open, InReview, Resolved, Discarded
        public string? AssignedTo { get; set; }
        public string? ResolvedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public byte[] RowVersion { get; set; } = null!;

        // Navigation Properties
        public CleanedRecord CleanedRecord { get; set; } = null!;
        public ApplicationUser? AssignedToUser { get; set; }
        public ApplicationUser? ResolvedByUser { get; set; }
        public ICollection<QuarantineFailure> Failures { get; set; } = new List<QuarantineFailure>();
        public ICollection<ReviewAction> ReviewActions { get; set; } = new List<ReviewAction>();
    }
}
