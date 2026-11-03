using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;
public class QuarantineItemConfiguration : IEntityTypeConfiguration<QuarantineItem>
{
    public void Configure(EntityTypeBuilder<QuarantineItem> builder)
    {
        builder.ToTable(nameof(QuarantineItem));
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.RuleSetVersionId });

        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.AssignedTo).HasMaxLength(450);
        builder.Property(x => x.ResolvedBy).HasMaxLength(450);
        builder.Property(x => x.CreatedAt).HasPrecision(3).IsRequired();
        builder.Property(x => x.ResolvedAt).HasPrecision(3);
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasIndex(x => x.CleanedRecordId).IsUnique();
        builder.HasIndex(x => new { x.Status, x.CreatedAt });

        builder.HasOne(x => x.CleanedRecord)
            .WithOne(c => c.QuarantineItem)
            .HasForeignKey<QuarantineItem>(x => new { x.CleanedRecordId, x.RuleSetVersionId })
            .HasPrincipalKey<CleanedRecord>(c => new { c.Id, c.RuleSetVersionId });
        builder.HasOne(x => x.AssignedToUser)
                .WithMany(u => u.AssignedQuarantineItems)
                .HasForeignKey(x => x.AssignedTo);

        builder.HasOne(x => x.ResolvedByUser)
            .WithMany(u => u.ResolvedQuarantineItems)
            .HasForeignKey(x => x.ResolvedBy);
    }
}
