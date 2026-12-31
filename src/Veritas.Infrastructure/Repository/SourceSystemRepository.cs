using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Veritas.Application.Repository;
using Veritas.Domain.Entities;
using Veritas.Infrastructure.Persistence;

namespace Veritas.Infrastructure.Repository;

public class SourceSystemRepository: ISourceSystemRepository
{
    private readonly VeritasDbContext _context;
    public  SourceSystemRepository(VeritasDbContext context)
    {
        _context = context;
    }
    public async Task<SourceSystem?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.SourceSystems.FirstOrDefaultAsync(l => l.Id == id, ct);

    }

    public async Task<IReadOnlyList<SourceSystem>> ListAsync (bool includeInactive , CancellationToken ct = default)
    {
        var query = _context.SourceSystems.AsNoTracking();
        if(!includeInactive)
        {
            query = query.Where(l => l.IsActive);


        }
        return await query.OrderBy(s=> s.Name).ToListAsync(ct);
    }



    public void Add(SourceSystem source)
    {
        _context.SourceSystems.Add(source);
    }
    public void Remove(SourceSystem source)
    {
        _context.SourceSystems.Remove(source);
    }
    public void SetExpectedRowVersion(SourceSystem source , byte[] rowVersion)
    {
        _context.Entry(source).Property(s=>s.RowVersion).OriginalValue = rowVersion;
    }
}
