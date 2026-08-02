using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EF.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasOne(o => o.UserStore)
                   .WithMany(us => us.Orders)
                   .HasForeignKey(o => o.UserStoreId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Products)
                   .WithMany(p => p.Orders)
                   .UsingEntity(j => j.ToTable("OrderProducts"));

        }
    }
}
