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

    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(x => x.Type)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            // ---- BankAccount ilə əlaqələr ----
            builder.HasOne(x => x.FromAccount)
                .WithMany(x => x.SentTransactions) // BankAccount entity-də collection olmalıdır
                .HasForeignKey(x => x.FromAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ToAccount)
                .WithMany(x => x.ReceivedTransactions) // BankAccount entity-də collection olmalıdır
                .HasForeignKey(x => x.ToAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---- Card ilə əlaqələr ----
            builder.HasOne(x => x.FromCard)
                .WithMany(x => x.SentTransactions) // Card entity-də collection olmalıdır
                .HasForeignKey(x => x.FromCardId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ToCard)
                .WithMany(x => x.ReceivedTransactions) // Card entity-də collection olmalıdır
                .HasForeignKey(x => x.ToCardId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
