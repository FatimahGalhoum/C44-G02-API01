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
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.Property(X =>X.Price).HasPrecision(8, 2);
            builder.OwnsOne(X => X.Product, p =>
            {
                p.Property(p => p.ProductName).HasMaxLength(100);
                p.Property(p => p.PictureUrl).HasMaxLength(200);
            });
        }
    }
}
