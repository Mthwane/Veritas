using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class LoadBatchConfiguration:IEntityTypeConfiguration<LoadBatch>
{
    public void Configure (EntityTypeBuilder<LoadBatch> builder)
    {
        builder.ToTable(nameof(LoadBatch));
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.SourceSystemId });

        builder.Property(x => x.UploadedBy).HasMaxLength(450).IsRequired();
        builder.Property(x => x.FileName).HasMaxLength(260).IsRequired();
        builder.Property(x => x.FileChecksum).HasMaxLength(32).IsFixedLength().IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.UploadedAt).HasPrecision(3).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasIndex(x => new { x.SourceSystemId, x.FileChecksum }).IsUnique();

        builder.HasOne(x => x.SourceSystem)
            .WithMany(s => s.LoadBatches)
            .HasForeignKey(x => x.SourceSystemId);
        builder.HasOne(x => x.UploadedByUser)
                .WithMany(u => u.UploadedBatches)
                .HasForeignKey(x => x.UploadedBy);

    }
}

    

