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

            
            builder.HasOne(x => x.FromAccount)
                .WithMany(x => x.SentTransactions) 
                .HasForeignKey(x => x.FromAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ToAccount)
                .WithMany(x => x.ReceivedTransactions) 
                .HasForeignKey(x => x.ToAccountId)
                .OnDelete(DeleteBehavior.Restrict);

           
            builder.HasOne(x => x.FromCard)
                .WithMany(x => x.SentTransactions) 
                .HasForeignKey(x => x.FromCardId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ToCard)
                .WithMany(x => x.ReceivedTransactions) 
                .HasForeignKey(x => x.ToCardId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
