using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EF.Configurations
{
    public class UserStoreConfiguration : IEntityTypeConfiguration<UserStore>
    {
        public void Configure(EntityTypeBuilder<UserStore> builder)
        {
            builder.HasOne(x => x.UserStoreNotifications).WithOne(x => x.UserStore).HasForeignKey<UserStoreNotifiactions>(x => x.UserStoreId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Locations).WithOne(x => x.UserStore).HasForeignKey(x => x.UserStoreId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Reviews).WithOne(x => x.UserStore).HasForeignKey(x => x.UserStoreId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Orders).WithOne(x => x.UserStore).HasForeignKey(x => x.UserStoreId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Products).WithOne(x => x.UserStore).HasForeignKey(x => x.UserStoreId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.PaymentMethods).WithOne(x => x.UserStore).HasForeignKey(x => x.UserStoreId).OnDelete(DeleteBehavior.Cascade);
           
        }
    }
}
