using ECommerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
           builder.HasMany(o => o.Items)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(o=>o.SupTotal)
                .HasColumnType("decimal(8,2)");

            builder.OwnsOne(o => o.ShipToAddress, a =>
            {
                a.Property(p => p.City).HasMaxLength(50);
                a.Property(p => p.Country).HasMaxLength(50);
                a.Property(p => p.Street).HasMaxLength(50);
                a.Property(p => p.FirstName).HasMaxLength(50);
                a.Property(p => p.LastName).HasMaxLength(50);
            });


            builder.Property(o => o.Status)
                .HasConversion<string>().HasMaxLength(50);


        }
    }
}
