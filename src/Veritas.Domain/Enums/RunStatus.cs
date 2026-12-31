using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Domain.Enums;

public enum RunStatus
{
     Unknown=0,
     Pending = 1,
     Runnning =2,
     Completed = 3,
     Failed = 4,
     Cancelled = 5,

}
