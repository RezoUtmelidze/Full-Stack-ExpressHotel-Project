using ExpressHotel.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Infrastructure.Persistance.Data.Config
{
    public class ManagerConfiguration : IEntityTypeConfiguration<ManagerHotel>
    {
        public void Configure(EntityTypeBuilder<ManagerHotel> builder)
        {
            builder.ToTable("Managers");
            builder.HasKey(m => m.UserId);

            builder.HasOne(m => m.Hotel)
                .WithMany(h => h.Managers)
                .HasForeignKey(m => m.HotelId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
