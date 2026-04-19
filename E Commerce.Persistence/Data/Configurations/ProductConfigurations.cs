using E_Commerce.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.Configurations
{
    public class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(b => b.Name)
                   .HasMaxLength(100);

            builder.Property(b=>b.Description)
                   .HasMaxLength(200);

            builder.Property(b=>b.PictureUrl)
                   .HasMaxLength(200);

            builder.HasOne(b => b.ProductBrand)
                   .WithMany();

            builder.Property(b => b.Price)
                    .HasPrecision(18, 2);

            builder.HasOne(b=>b.ProductBrand)
                    .WithMany()
                    .HasForeignKey(b=>b.BrandtId);

            builder.HasOne(b => b.type)
                   .WithMany()
                   .HasForeignKey(b=>b.Typeid);
            
                   
        }
    }
}
