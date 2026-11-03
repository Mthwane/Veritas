using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    public class StagingRecord
    {
        public long Id { get; set; }
        public long BatchId { get; set; }
        public int RowNumber { get; set; }
        public string RawPayload { get; set; } = null!;
        public byte[] RowHash { get; set; } = null!;
        public DateTime IngestedAt { get; set; }

        // Navigation Properties
        public LoadBatch Batch { get; set; } = null!;
        public ICollection<CleanedRecord> CleanedRecords { get; set; } = new List<CleanedRecord>();
    }
}
