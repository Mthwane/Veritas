using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Domain.Enums;

public enum RuleType
{
    Unknown = 0,
    Trim = 1,
    RegexReplace = 2,
    SafeCast = 3,
    Map = 4,
    Validate = 5,
    Dedup = 6
}
