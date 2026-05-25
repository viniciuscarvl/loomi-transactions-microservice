using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Infrastructure.Persistence.Configurations;

internal sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.SenderUserId).HasColumnName("sender_user_id").IsRequired();
        builder.Property(t => t.ReceiverUserId).HasColumnName("receiver_user_id").IsRequired();
        builder.Property(t => t.Amount).HasColumnName("amount").HasPrecision(18, 4).IsRequired();
        builder.Property(t => t.Description)
            .HasColumnName("description").HasMaxLength(500).IsRequired();
        builder.Property(t => t.Status)
            .HasColumnName("status").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(t => t.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasMany(t => t.LedgerEntries)
            .WithOne()
            .HasForeignKey(e => e.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(t => t.LedgerEntries).HasField("_ledgerEntries");
    }
}
