using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Application.Repository;

public interface ILoadBatchRepository
{
    Task<LoadBatch?> GetByIdAsync(long id, CancellationToken ct = default);
    void Add(LoadBatch batch);
    void Remove(LoadBatch batch);
}
