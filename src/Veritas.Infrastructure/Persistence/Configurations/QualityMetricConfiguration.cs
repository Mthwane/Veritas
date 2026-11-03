using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class QualityMetricConfiguration : IEntityTypeConfiguration<QualityMetric>
{
    public void Configure(EntityTypeBuilder<QualityMetric> builder)
    {
        builder.ToTable(nameof(QualityMetric));
        builder.HasKey(x => x.Id);

        builder.Property(x => x.MetricName).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Value).HasPrecision(9, 4).IsRequired();
        builder.Property(x => x.ThresholdValue).HasPrecision(9, 4).IsRequired();
        builder.Property(x => x.ComparisonOperator).HasMaxLength(2).IsRequired();
        builder.Property(x => x.Unit).HasMaxLength(20);
        builder.Property(x => x.Passed).IsRequired();
        builder.Property(x => x.MeasuredAt).HasPrecision(3).IsRequired();

        builder.HasIndex(x => new { x.ProcessingRunId, x.MetricName });

        builder.HasOne(x => x.ProcessingRun)
            .WithMany(r => r.QualityMetrics)
            .HasForeignKey(x => x.ProcessingRunId);

        builder.HasOne(x => x.StageRun)
            .WithMany(s => s.QualityMetrics)
            .HasForeignKey(x => x.StageRunId);
    }
}
