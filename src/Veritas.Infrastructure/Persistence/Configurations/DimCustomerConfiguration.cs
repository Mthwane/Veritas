using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class DimCustomerConfiguration : IEntityTypeConfiguration<DimCustomer>
{
    public void Configure(EntityTypeBuilder<DimCustomer> builder)
    {
        builder.ToTable(nameof(DimCustomer));
        builder.HasKey(x => x.CustomerKey);

        builder.Property(x => x.BusinessKey).HasMaxLength(50).IsRequired();
        builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.Phone).HasMaxLength(20);
        builder.Property(x => x.City).HasMaxLength(100);
        builder.Property(x => x.ValidFrom).HasPrecision(3).IsRequired();
        builder.Property(x => x.ValidTo)
            .HasPrecision(3)
            .HasDefaultValue(new DateTime(9999, 12, 31))
            .IsRequired();
        builder.Property(x => x.IsCurrent).IsRequired();
        builder.Property(x => x.RowHash).HasMaxLength(32).IsFixedLength().IsRequired();

        builder.HasIndex(x => new { x.SourceSystemId, x.BusinessKey, x.ValidFrom }).IsUnique();
        builder.HasIndex(x => new { x.SourceSystemId, x.BusinessKey });

        builder.HasOne(x => x.SourceSystem)
            .WithMany(s => s.Customers)
            .HasForeignKey(x => x.SourceSystemId);

        builder.HasOne(x => x.CleanedRecord)
            .WithMany(c => c.Customers)
            .HasForeignKey(x => x.CleanedRecordId);
    }
}
