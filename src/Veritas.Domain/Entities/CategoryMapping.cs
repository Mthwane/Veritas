using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities
{
    public class CategoryMapping
    {

        public int Id { get; set; }
        public int RuleSetVersionId { get; set; }
        public string FieldName { get; set; } = null!;
        public string RawValue { get; set; } = null!;
        public string CanonicalValue { get; set; } = null!;

        // Navigation Properties
        public RuleSetVersion RuleSetVersion { get; set; } = null!;
    }
}
