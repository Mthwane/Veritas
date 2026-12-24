using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Veritas.Domain.Enums;

namespace Veritas.Application.Common.Models;

/// <summary>
/// One Value fround in free text , Raw is what is mached 
/// </summary>
/// <param name="Kind"></param>
/// <param name="Raw"></param>
/// <param name="Canonical"></param>
public sealed record ExtractedValue(FieldKind Kind , string Raw, string Canonical,string ? Label = null);
