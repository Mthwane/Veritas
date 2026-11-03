using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ChainSeq).IsRequired();
        builder.Property(x => x.EntityType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.EntityId).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Action).HasMaxLength(20).IsRequired();
        builder.Property(x => x.OldValues).IsUnicode();
        builder.Property(x => x.NewValues).IsUnicode();
        builder.Property(x => x.UserId).HasMaxLength(450);
        builder.Property(x => x.UserNameSnapshot).HasMaxLength(256);
        builder.Property(x => x.OccurredAt).HasPrecision(3).IsRequired();
        builder.Property(x => x.HashVersion).IsRequired();
        builder.Property(x => x.PrevHash).HasMaxLength(32).IsFixedLength().IsRequired();
        builder.Property(x => x.Hash).HasMaxLength(32).IsFixedLength().IsRequired();

        builder.HasIndex(x => x.ChainSeq).IsUnique();
        builder.HasIndex(x => new { x.EntityType, x.EntityId, x.OccurredAt });
        builder.HasIndex(x => x.UserId);

        builder.HasOne(x => x.User)
            .WithMany(u => u.AuditLogs)
            .HasForeignKey(x => x.UserId);
    }
    
}
