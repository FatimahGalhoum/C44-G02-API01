using E_Commerce.Domain.Entities.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.Configurations.OrderModuleConfigurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.Subtotal)
                .HasPrecision(8, 2);

            builder.OwnsOne(o => o.Address, a =>
            {
                a.Property(ad => ad.FirstName).HasMaxLength(50);
                a.Property(ad => ad.LastName).HasMaxLength(50);
                a.Property(ad => ad.Street).HasMaxLength(100);
                a.Property(ad => ad.City).HasMaxLength(50);
                a.Property(ad => ad.Country).HasMaxLength(50);
            });
        }
    }
}
