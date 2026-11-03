using System;
using System.Collections.Generic;
using System.Text;
using Veritas.Domain.Entities;

namespace Veritas.Application.Repository;

 public interface  IQuarantineItemRepository
{
    Task <QuarantineItem?> GetByIdAsync(int id, CancellationToken ct = default);
    void Add(QuarantineItem quarantineItem);
    void Remove(QuarantineItem quarantineItem);
}
