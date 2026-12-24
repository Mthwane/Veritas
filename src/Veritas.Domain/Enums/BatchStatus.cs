using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Domain.Enums;

public enum BatchStatus
{
    Started = 0,
    Pending = 1,
    Processing = 2,
    Completed = 3,
    Failed = 4,
    Rejected = 5,
}
