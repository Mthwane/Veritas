using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    public class DimLocation

    {
        public int LocationKey { get; set; }
        public string Province { get; set; } = null!;
        public string City { get; set; } = null!;
        public string? Suburb { get; set; }
        public string? PostalCode { get; set; }

        // Navigation Properties
        public ICollection<FactCustomerActivity> CustomerActivities { get; set; } = new List<FactCustomerActivity>();
    }
}
