using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Application.Interface;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
