using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Veritas.Application.Dtos.Handlers.SourceSystemSlice;

namespace Veritas.Application.Repository;

public interface ISourceSystemRepository
{
    Task<SourceSystem?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<SourceSystem>> ListAsync(bool includeInactive, CancellationToken ct = default);
    void Add(SourceSystem source);
    void Remove(SourceSystem source);
    /// <summary>
    /// Tells the database layer which RowVersion the client last saw, so the UPDATE only
    /// succeeds if nobody else changed the row since then.
    /// </summary>
    void SetExpectedRowVersion(SourceSystem source, byte[] rowVersion);
}
