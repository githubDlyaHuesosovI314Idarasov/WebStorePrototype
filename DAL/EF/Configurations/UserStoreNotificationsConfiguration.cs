using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EF.Configurations
{
    public class UserStoreNotificationsConfiguration : IEntityTypeConfiguration<UserStoreNotifiactions>
    {
        public void Configure(EntityTypeBuilder<UserStoreNotifiactions> builder)
        {
            builder.HasOne(x => x.UserStore).WithOne(x => x.UserStoreNotifications).HasForeignKey<UserStore>(x => x.UserStoreNotificationsId).OnDelete(DeleteBehavior.Cascade);
            builder.OwnsMany(x => x.Notifications, p =>
            {
                p.Property(n => n.Title).HasMaxLength(100);
                p.Property(n => n.ThumbnailUrl);
                p.Property(n => n.Text).HasMaxLength(1024);
            });
        }
    }
}
