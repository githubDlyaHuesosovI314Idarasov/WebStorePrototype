using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EF.Configurations
{
    public class CartProductConfiguration : IEntityTypeConfiguration<CartProduct>
    {
        public void Configure(EntityTypeBuilder<CartProduct> builder)
        {
            builder.HasOne(x => x.Product).WithMany(x => x.CartProducts).HasForeignKey(x => x.ProductId);

            builder.HasIndex(x => new { x.UserId, x.ProductId }).IsUnique().HasFilter("\"UserId\" IS NOT NULL").HasDatabaseName("IX_CartProducts_UserId_ProductId");
            builder.HasIndex(x => new { x.AnonymousId, x.ProductId }).IsUnique().HasFilter("\"AnonymousId\" IS NOT NULL").HasDatabaseName("IX_CartProducts_AnonymousId_ProductId");
            builder.ToTable(t => t.HasCheckConstraint("CK_CartProducts_Owner", "(\"UserId\" IS NOT NULL) <> (\"AnonymousId\" IS NOT NULL)"));
        }
    }
}
