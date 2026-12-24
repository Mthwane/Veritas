using System;
using System.Collections.Generic;
using System.Text;
using Veritas.Application.Common.Models;
using Veritas.Domain.Entities;

namespace Veritas.Application.Common.Interfaces;

public interface IInformationExtractor
{
    IReadOnlyList<ExtractedValue> Extract(string text);
}
