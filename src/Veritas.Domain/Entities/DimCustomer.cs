using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    public class DimCustomer
    {
        public int CustomerKey { get; set; }
        public int SourceSystemId { get; set; }
        public long? CleanedRecordId { get; set; }
        public string BusinessKey { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? City { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public bool IsCurrent { get; set; }
        public byte[] RowHash { get; set; } = null!;

        // Navigation Properties
        public SourceSystem SourceSystem { get; set; } = null!;
        public CleanedRecord? CleanedRecord { get; set; }
        public ICollection<FactCustomerActivity> CustomerActivities { get; set; } = new List<FactCustomerActivity>();
    }
}
