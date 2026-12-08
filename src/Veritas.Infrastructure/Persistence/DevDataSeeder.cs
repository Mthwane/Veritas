using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Veritas.Application.Common.Interfaces;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence;

public static class DevDataSeeder //Update to application layer , add to DI
{
    public static async Task SeedAsync(VeritasDbContext context, CancellationToken ct = default)
    {
        const string userId = "dev-user-001";
        const string Name = "DevCsvSouce";
        if (!await context.Set<ApplicationUser>().AnyAsync(x => x.Id == userId, ct))
        {
            context.Set<ApplicationUser>().Add(new ApplicationUser
            {
                Id = userId,
                UserName = "dev@veritas.local",
                NormalizedUserName = "DEV@VERITAS.LOCAL",
                Email = "dev@veritas.local",
                NormalizedEmail = "DEV@VERITAS.LOCAL",
                EmailConfirmed = true,
                DisplayName = "Dev User",
                IsActive = true,
                SecurityStamp = Guid.NewGuid().ToString()
            });
        }
        if (!await context.Set<SourceSystem>().AnyAsync(x => x.Name == Name, ct))
        {
            context.Set<SourceSystem>().Add(new SourceSystem
            {
                Name = Name,
                ExpectedFormat = "CSV",
                IsActive = true,
                CreatedAt = DateTime.Now
                
            });
        }
        context.SaveChanges();
    }
}
