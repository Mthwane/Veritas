using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class ReviewActionConfiguration : IEntityTypeConfiguration<ReviewAction>
{
    public void Configure(EntityTypeBuilder<ReviewAction> builder)
    {
        builder.ToTable(nameof(ReviewAction));
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ActionedBy).HasMaxLength(450).IsRequired();
        builder.Property(x => x.ActionType).HasMaxLength(20).IsRequired();
        builder.Property(x => x.FromStatus).HasMaxLength(20);
        builder.Property(x => x.ToStatus).HasMaxLength(20);
        builder.Property(x => x.FieldName).HasMaxLength(100);
        builder.Property(x => x.OldValue).HasMaxLength(1000);
        builder.Property(x => x.NewValue).HasMaxLength(1000);
        builder.Property(x => x.Comment).HasMaxLength(500);
        builder.Property(x => x.ActionedAt).HasPrecision(3).IsRequired();

        builder.HasIndex(x => new { x.QuarantineItemId, x.ActionedAt });

        builder.HasOne(x => x.QuarantineItem)
            .WithMany(q => q.ReviewActions)
            .HasForeignKey(x => x.QuarantineItemId);

        builder.HasOne(x => x.QuarantineFailure)
            .WithMany(f => f.ReviewActions)
            .HasForeignKey(x => new { x.QuarantineFailureId, x.QuarantineItemId })
            .HasPrincipalKey(f => new { f.Id, f.QuarantineItemId });

        builder.HasOne(x => x.ActionedByUser)
            .WithMany(u => u.ReviewActions)
            .HasForeignKey(x => x.ActionedBy);
    }
}
