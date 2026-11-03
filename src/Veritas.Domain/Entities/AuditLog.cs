using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    public class AuditLog
    {
        public long Id { get; set; }
        public long ChainSeq { get; set; }
        public string EntityType { get; set; } = null!;
        public string EntityId { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? UserId { get; set; }
        public string? UserNameSnapshot { get; set; }
        public DateTime OccurredAt { get; set; }
        public byte HashVersion { get; set; }
        public byte[] PrevHash { get; set; } = null!;
        public byte[] Hash { get; set; } = null!;

        // Navigation Properties
        public ApplicationUser? User { get; set; }
    }
}
