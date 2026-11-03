using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Application.Repository;

public interface  ISourceSystemRepository
{
    Task<SourceSystem> GetByIdAsync(int id, CancellationToken ct = default);
    void Add(SourceSystem batch);
    void Remove(SourceSystem batch);
}
