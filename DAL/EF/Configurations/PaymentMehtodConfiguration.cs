using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EF.Configurations
{
    public class PaymentMehtodConfiguration : IEntityTypeConfiguration<PaymentMethod>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<PaymentMethod> builder)
        {
            builder.HasOne(pm => pm.UserStore)
                   .WithMany(us => us.PaymentMethods)
                   .HasForeignKey(pm => pm.UserStoreId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
