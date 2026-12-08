using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Application.Common.Interfaces;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
