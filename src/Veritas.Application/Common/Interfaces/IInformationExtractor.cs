using System;
using System.Collections.Generic;
using System.Text;
using Veritas.Domain.Entities;

namespace Veritas.Application.Common.Interfaces;

public interface IInformationExtractor
{
    IReadOnlyList<CategoryMapping> Extract(string text);
}
