using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public  class BatchStageRunConfiguration:IEntityTypeConfiguration<BatchStageRun>
{
    public  void Configure (EntityTypeBuilder<BatchStageRun> builder)
    {
        builder.ToTable(nameof(BatchStageRun));
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Stage).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.StartedAt).HasPrecision(3);
        builder.Property(x => x.CompletedAt).HasPrecision(3);
        builder.Property(x => x.ErrorMessage).HasMaxLength(4000);

        builder.HasIndex(x => new { x.ProcessingRunId, x.Stage }).IsUnique();

        builder.HasOne(x => x.ProcessingRun)
            .WithMany(r => r.StageRuns)
            .HasForeignKey(x => x.ProcessingRunId);
    }
}
