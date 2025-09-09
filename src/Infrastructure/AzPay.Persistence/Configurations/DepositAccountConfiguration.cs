using AzPay.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace AzPay.Persistence.Configurations
{
    public class DepositAccountConfiguration : IEntityTypeConfiguration<DepositAccount>
    {
        public void Configure(EntityTypeBuilder<DepositAccount> builder)
        {
            builder.ToTable("DepositAccounts");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.UserId)
                   .IsRequired();

            builder.Property(d => d.Principal)
                   .HasColumnType("decimal(18,2)") // pul üçün uyğun precision
                   .IsRequired();

            builder.Property(d => d.InterestRate)
                   .HasColumnType("decimal(5,2)") // məsələn: 5.25% kimi
                   .IsRequired();
            builder.Property(d => d.Term)
           .HasConversion<int>()
           .IsRequired();

            builder.Property(d => d.StartDate)
                   .IsRequired();

            builder.Property(d => d.EndDate)
                   .IsRequired();

            builder.Property(d => d.IsClosed)
                   .HasDefaultValue(false);

           
        }
    }
}
