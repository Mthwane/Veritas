using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations
{

    public class StagingRecordConfiguration : IEntityTypeConfiguration<StagingRecord>
    {
        public void Configure(EntityTypeBuilder<StagingRecord> builder)
        {
            builder.ToTable(nameof(StagingRecord));
            builder.HasKey(x => x.Id);

            builder.Property(x => x.RowNumber).IsRequired();
            builder.Property(x => x.RawPayload).IsUnicode().IsRequired();
            builder.Property(x => x.RowHash).HasMaxLength(32).IsFixedLength().IsRequired();
            builder.Property(x => x.IngestedAt).HasPrecision(3).IsRequired();

            builder.HasIndex(x => new { x.BatchId, x.RowNumber }).IsUnique();

            builder.HasOne(x => x.Batch)
                .WithMany(b => b.StagingRecords)
                .HasForeignKey(x => x.BatchId);
        }

    }
}
