using ERP.Domain.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Persistence;
internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Type)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(o => o.Content)
            .IsRequired()
            .HasMaxLength(8000);

        builder.Property(o => o.OccurredOn)
            .IsRequired();

        builder.Property(o => o.ProcessedOn)
            .IsRequired(false);

        builder.Property(o => o.RetryCount)
            .IsRequired();

        builder.Property(o => o.LastError)
            .HasMaxLength(4000)
            .IsRequired(false);

        // Index for efficient querying of pending messages.
        // Note: A filtered index (WHERE ProcessedOn IS NULL) would be ideal but is
        // provider-specific (SQL Server uses brackets, PostgreSQL uses double-quotes).
        // The LINQ query in OutboxMessageRepository.GetPendingAsync already filters
        // by ProcessedOn == null, so this index still improves lookup performance.
        builder.HasIndex(o => o.ProcessedOn)
            .HasDatabaseName("IX_OutboxMessages_Pending");

        // Index on OccurredOn for ordered processing
        builder.HasIndex(o => o.OccurredOn)
            .HasDatabaseName("IX_OutboxMessages_OccurredOn");
    }
}
