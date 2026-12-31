using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Domain.Enums;

public  enum ProcessingStage
{
    Unknown = 0,
    Parsing = 1,
    Staging = 2,
    Cleaning = 3,
    Deduplication = 4,
    Quarintine = 5,
    Loading = 6
}
