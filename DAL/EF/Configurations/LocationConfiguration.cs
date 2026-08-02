using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EF.Configurations
{
    internal class LocationConfiguration : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> builder)
        {
            builder.HasMany(x => x.Stocks).WithOne(x => x.Location).HasForeignKey(x => x.LocationId);
            builder.HasOne(x => x.UserStore).WithMany(x => x.Locations).HasForeignKey(x => x.UserStoreId);
            builder.OwnsOne(x => x.Address, a =>
            {
                a.OwnsOne(x => x.City, c =>
                {
                    c.Property(p => p.Name).HasMaxLength(100);
                    c.Property(p => p.State).HasMaxLength(100);
                    c.Property(p => p.District).HasMaxLength(100);
                    c.Property(p => p.Country).HasMaxLength(100);
                    c.Property(p => p.PostalCode).HasMaxLength(20);
                });

                a.OwnsOne(x => x.Street, s =>
                {
                    s.Property(p => p.Name).HasMaxLength(100);
                    s.Property(p => p.State).HasMaxLength(100);
                    s.Property(p => p.City).HasMaxLength(100);
                    s.Property(p => p.Suburb).HasMaxLength(100);
                    s.Property(p => p.PostalCode).HasMaxLength(20);
                });

                a.Property(p => p.HouseNumber);
            });
        }
    }
}
