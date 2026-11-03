using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Veritas.Application.Repository;
using Veritas.Domain.Entities;
using Veritas.Infrastructure.Persistence;

namespace Veritas.Infrastructure.Repository;

public sealed class QuarantineItemRepository:IQuarantineItemRepository
{

        private readonly VeritasDbContext _context;
        public QuarantineItemRepository(VeritasDbContext context)
        {
            _context = context;
        }
        public async Task<QuarantineItem?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.QuarantineItems
            
            .FirstOrDefaultAsync(l => l.Id == id, ct);

        }
    
        public Task<QuarantineItem?> GetByIdWithFailuresAsync(int id, CancellationToken ct = default)
       {
        return _context.QuarantineItems
            .Include(q => q.Failures) 
            .FirstOrDefaultAsync(q => q.Id == id, ct);
         }
        public void Add(QuarantineItem items)
        {
            _context.QuarantineItems.Add(items);
        }
        public void Remove(QuarantineItem items)
        {
            _context.QuarantineItems.Remove(items);
        }


    }

