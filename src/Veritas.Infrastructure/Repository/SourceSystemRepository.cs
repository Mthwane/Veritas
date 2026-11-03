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
    public void Add(SourceSystem source)
    {
        _context.SourceSystems.Add(source);
    }
    public void Remove(SourceSystem source)
    {
        _context.SourceSystems.Remove(source);
    }
}
