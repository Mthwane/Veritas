using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class FactCustomerActivityConfiguration : IEntityTypeConfiguration<FactCustomerActivity>
{
    public void Configure(EntityTypeBuilder<FactCustomerActivity> builder)
    {
        builder.ToTable(nameof(FactCustomerActivity));
        builder.HasKey(x => x.FactId);

        builder.Property(x => x.Measure1).HasPrecision(18, 2);
        builder.Property(x => x.LoadedAt).HasPrecision(3).IsRequired();

        builder.HasIndex(x => x.CleanedRecordId).IsUnique();
        builder.HasIndex(x => x.CustomerKey);
        builder.HasIndex(x => x.DateKey);
        builder.HasIndex(x => x.LocationKey);
        builder.HasIndex(x => x.ProcessingRunId);

        builder.HasOne(x => x.Customer)
            .WithMany(c => c.CustomerActivities)
            .HasForeignKey(x => x.CustomerKey);

        builder.HasOne(x => x.Date)
            .WithMany(d => d.CustomerActivities)
            .HasForeignKey(x => x.DateKey);

        builder.HasOne(x => x.Location)
            .WithMany(l => l.CustomerActivities)
            .HasForeignKey(x => x.LocationKey);

        builder.HasOne(x => x.CleanedRecord)
            .WithMany(c => c.CustomerActivities)
            .HasForeignKey(x => new { x.CleanedRecordId, x.ProcessingRunId })
            .HasPrincipalKey(c => new { c.Id, c.ProcessingRunId });
    }
}
