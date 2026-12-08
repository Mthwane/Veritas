using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Domain.Enums;
/// <summary>
/// What Kind of value an Extractor found , Stored in the Database 
/// </summary>
public enum FeildKind
{
    Title = 0,
    Date,
    DueDate,
    Amount,
    InvoiceNumber,
    OrderNumber,
    AccountNumber,
    Email,
    Phone,
    Url,
    PersonName,
    TaxId,
    Language
}
