using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    public class DimDate
    {
        public int DateKey { get; set; } // yyyymmdd
        public DateOnly FullDate { get; set; }
        public string DayName { get; set; } = null!;
        public byte Month { get; set; }
        public byte Quarter { get; set; }
        public short Year { get; set; }

        // Navigation Properties
        public ICollection<FactCustomerActivity> CustomerActivities { get; set; } = new List<FactCustomerActivity>();
    }
}
