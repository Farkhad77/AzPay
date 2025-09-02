using AzPay.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Configurations
{
    public class TradeConfiguration : IEntityTypeConfiguration<Trade>
    {
        public void Configure(EntityTypeBuilder<Trade> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Quantity)
                .HasColumnType("decimal(18,4)");

            builder.Property(x => x.Price)
                .HasColumnType("decimal(18,4)");

            builder.HasOne(x => x.User)
                .WithMany(u => u.Trades)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Asset)
                .WithMany()
                .HasForeignKey(x => x.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Property(x => x.ProfitLoss)
        .HasColumnType("decimal(18,4)")
        .IsRequired(false); // yalnız Sell zamanı dolacaq, null ola bilər

            builder.Property(x => x.Status)
                .HasConversion<int>() // Enum-u int kimi saxla
                .IsRequired();

            builder.Property(x => x.ReferenceCode)
                .HasMaxLength(100)
                .IsRequired();
        }
    }
}
