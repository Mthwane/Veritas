using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Veritas.Application.Repository;
using Veritas.Infrastructure.Persistence;

namespace Veritas.Infrastructure.Repository;

public sealed class LoadBatchRepository : ILoadBatchRepository
{
    private readonly VeritasDbContext _context;
    public LoadBatchRepository(VeritasDbContext context)
    {
        _context = context;
    }
    public async Task<LoadBatch?> GetByIdAsync(long  id,CancellationToken ct = default)
    {
        return await _context.LoadBatches.FirstOrDefaultAsync(l => l.Id == id, ct);

    }
    public void Add(LoadBatch batch)
    {
        _context.LoadBatches.Add(batch);
    }
    public void Remove (LoadBatch batch)
    {
        _context.LoadBatches.Remove(batch);
    }
    

}



