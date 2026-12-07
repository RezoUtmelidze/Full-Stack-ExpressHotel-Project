using ExpressHotel.Domain.Entities;
using ExpressHotel.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpressHotel.Infrastructure.Persistance.Data.Config
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("Reservations");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.GuestUserId).IsRequired();

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(r => r.GuestUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(r => r.ReservationRooms)
                .WithOne(rm => rm.Reservation)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
