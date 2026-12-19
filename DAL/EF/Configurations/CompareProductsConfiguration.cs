using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EF.Configurations
{
    public class ComparedProductConfiguration : IEntityTypeConfiguration<ComparedProduct>
    {
        public void Configure(EntityTypeBuilder<ComparedProduct> builder)
        {
            builder.HasOne(x => x.Product).WithMany(x => x.ComparedProducts).HasForeignKey(x => x.ProductId);

            builder.HasIndex(x =>  new {x.UserId, x.ProductId }).IsUnique().HasFilter("\"UserId\" IS NOT NULL").HasDatabaseName("IX_ComparedProducts_UserId_ProductId");
            builder.HasIndex(x => new {x.AnonymousId, x.ProductId }).IsUnique().HasFilter("\"AnonymousId\" IS NOT NULL").HasDatabaseName("IX_ComparedProducts_AnonymousId_ProductId");
            builder.ToTable(t => t.HasCheckConstraint("CK_ComparedProducts_Owner", "(\"UserId\" IS NOT NULL) <> (\"AnonymousId\" IS NOT NULL)"));
        }
    }
}
