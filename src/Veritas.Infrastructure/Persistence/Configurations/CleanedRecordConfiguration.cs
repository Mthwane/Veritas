using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class CleanedRecordConfiguration : IEntityTypeConfiguration<CleanedRecord>
{
    public void Configure(EntityTypeBuilder<CleanedRecord> builder)
    {
        builder.ToTable(nameof(CleanedRecord));
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.ProcessingRunId });
        builder.HasAlternateKey(x => new { x.Id, x.RuleSetVersionId });

        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.FullName).HasMaxLength(200);
        builder.Property(x => x.IdNumber).HasMaxLength(13).IsUnicode(false).IsFixedLength();
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.Phone).HasMaxLength(20);
        builder.Property(x => x.City).HasMaxLength(100);
        builder.Property(x => x.CleanedAt).HasPrecision(3).IsRequired();

        builder.HasIndex(x => new { x.StagingRecordId, x.ProcessingRunId }).IsUnique();
        builder.HasOne(x => x.StagingRecord)
                .WithMany(s => s.CleanedRecords)
                .HasForeignKey(x => x.StagingRecordId);

        builder.HasOne(x => x.ProcessingRun)
            .WithMany(r => r.CleanedRecords)
            .HasForeignKey(x => new { x.ProcessingRunId, x.RuleSetVersionId })
            .HasPrincipalKey(r => new { r.Id, r.RuleSetVersionId });

        builder.HasOne(x => x.DuplicateOf)
            .WithMany(x => x.Duplicates)
            .HasForeignKey(x => new { x.DuplicateOfId, x.ProcessingRunId })
            .HasPrincipalKey(x => new { x.Id, x.ProcessingRunId });
    }
}
