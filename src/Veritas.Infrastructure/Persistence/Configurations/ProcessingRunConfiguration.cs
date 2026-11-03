using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class ProcessingRunConfiguration : IEntityTypeConfiguration<ProcessingRun>
{
    public void Configure(EntityTypeBuilder<ProcessingRun> builder)
    {
        builder.ToTable(nameof(ProcessingRun));
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.RuleSetVersionId });

        builder.Property(x => x.TriggeredBy).HasMaxLength(450);
        builder.Property(x => x.AttemptNo).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.StartedAt).HasPrecision(3);
        builder.Property(x => x.CompletedAt).HasPrecision(3);
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasIndex(x => new { x.BatchId, x.AttemptNo }).IsUnique();

        builder.HasOne(x => x.Batch)
            .WithMany(b => b.ProcessingRuns)
            .HasForeignKey(x => new { x.BatchId, x.SourceSystemId })
            .HasPrincipalKey(b => new { b.Id, b.SourceSystemId });
        builder.HasOne(x => x.RuleSetVersion)
                .WithMany(v => v.ProcessingRuns)
                .HasForeignKey(x => new { x.RuleSetVersionId, x.SourceSystemId })
                .HasPrincipalKey(v => new { v.Id, v.SourceSystemId });

        builder.HasOne(x => x.TriggeredByUser)
            .WithMany(u => u.TriggeredRuns)
            .HasForeignKey(x => x.TriggeredBy);
    }
}
