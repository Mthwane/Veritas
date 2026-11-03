using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Veritas.Domain.Entities;


public class ReviewAction
{
    public long Id { get; set; }
    public long QuarantineItemId { get; set; }
    public long? QuarantineFailureId { get; set; }
    public string ActionedBy { get; set; } = null!;
    public string ActionType { get; set; } = null!;
    public string? FromStatus { get; set; }
    public string? ToStatus { get; set; }
    public string? FieldName { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? Comment { get; set; }
    public DateTime ActionedAt { get; set; }

    // Navigation Properties
    public QuarantineItem QuarantineItem { get; set; } = null!;
    public QuarantineFailure? QuarantineFailure { get; set; }
    public ApplicationUser ActionedByUser { get; set; } = null!;
}
