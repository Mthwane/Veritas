using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Veritas.Application.Repository;
using Veritas.Domain.Entities;
using Veritas.Infrastructure.Persistence;

namespace Veritas.Infrastructure.Repository;

public sealed class RuleSetRepository : IRuleSetRepository
{
    private readonly VeritasDbContext _context;
    public RuleSetRepository (VeritasDbContext context)
    {
        _context = context;
    }
    public async Task<RuleSet?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.RuleSets.FirstOrDefaultAsync(l => l.Id == id, ct);

    }
    public void Add(RuleSet rule)
    {
        _context.RuleSets.Add(rule);
    }
    public void Remove(RuleSet rule)
    {
        _context.RuleSets.Remove(rule);
    }
}
