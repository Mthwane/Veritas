using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{

    public class FactCustomerActivity
    {
        public long FactId { get; set; }
        public int CustomerKey { get; set; }
        public int DateKey { get; set; }
        public int LocationKey { get; set; }
        public long CleanedRecordId { get; set; }
        public long ProcessingRunId { get; set; }
        public decimal? Measure1 { get; set; }
        public int? Measure2 { get; set; }
        public DateTime LoadedAt { get; set; }

        // Navigation Properties
        public DimCustomer Customer { get; set; } = null!;
        public DimDate Date { get; set; } = null!;
        public DimLocation Location { get; set; } = null!;
        public CleanedRecord CleanedRecord { get; set; } = null!;
    }
}
