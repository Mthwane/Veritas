using System;
using System.Collections.Generic;
using System.Text;
using Veritas.Domain.Entities;

namespace Veritas.Application.Repository;

public  interface IRuleSetRepository
{
    Task<RuleSet> GetByIdAsync(int id, CancellationToken ct = default);
    void Add(RuleSet rule);
    void Remove(RuleSet rule);
}
