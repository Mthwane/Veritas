using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Domain.Enums;

public enum FailureAction
{
    Unknown = 0,
    RepairSilently = 1,
    RepairAndFlag = 2,
    Quarantine = 3,
    Reject = 4,

}
