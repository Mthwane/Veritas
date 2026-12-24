using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Domain.Enums;
/// <summary>
/// High level Classification of CVS Doccument
/// </summary>
    public enum DocumentCategory
    {
    Other = 0,
    Order,
    Invoice,
    Billing,
    Catalog,
    Contacts,
    Report,
    Statement,
    Logs,
    Analytics,
    Survey,
    Payroll
    }

