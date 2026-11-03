using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    

        public class RuleSet
        {
            public int Id { get; set; }
            public int SourceSystemId { get; set; }
            public string Name { get; set; } = null!;
            public DateTime CreatedAt { get; set; }

            // Navigation Properties
            public SourceSystem SourceSystem { get; set; } = null!;
            public ICollection<RuleSetVersion> Versions { get; set; } = new List<RuleSetVersion>();
        }
    }
