using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Configurations
{
    using AzPay.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class CardConfiguration : IEntityTypeConfiguration<Card>
    {
        public void Configure(EntityTypeBuilder<Card> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CardNumber)
                .IsRequired()
                .HasMaxLength(16);

            builder.HasIndex(x => x.CardNumber)
                .IsUnique();

            builder.Property(x => x.CVV)
                .IsRequired()
                .HasMaxLength(4);

            builder.Property(x => x.Balance)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(x => x.Status)
                .IsRequired();

            builder.HasOne(x => x.BankAccount)
                .WithMany(a => a.Cards) // ✅ BankAccount entity-də ICollection<Card> Cards olmalıdır
                .HasForeignKey(x => x.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.User)
                .WithMany(u => u.Cards)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---- Transaction əlaqələri ----
            builder.HasMany(x => x.SentTransactions)
                .WithOne(t => t.FromCard)
                .HasForeignKey(t => t.FromCardId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.ReceivedTransactions)
                .WithOne(t => t.ToCard)
                .HasForeignKey(t => t.ToCardId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
