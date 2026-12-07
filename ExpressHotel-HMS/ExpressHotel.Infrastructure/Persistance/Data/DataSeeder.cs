using ExpressHotel.Domain.Entities;
using ExpressHotel.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using System;

namespace ExpressHotel.Infrastructure.Persistance.Data
{
    public static class DataSeeder
    {
        public static void VerifyRefreshTokenIsUnique(this ModelBuilder builder)
        {
            builder.Entity<RefreshToken>()
                .HasIndex(r => r.Token)
                .IsUnique();
        }

        public static void SeedInitialData(this ModelBuilder builder)
        {
            builder.SeedHotels();
            builder.SeedRooms();
            builder.SeedUsers();
            builder.SeedManagers();
            builder.SeedReservations();
            builder.VerifyRefreshTokenIsUnique();
        }

        private static class SeedIds
        {
            // Hotels
            public static readonly Guid MainHotel =
                new("b8f9a2d1-4f3e-4c6d-9a2a-1d2b3c4e5f60");

            public static readonly Guid DowntownHotel =
                new("d3c1f2a4-7b8e-4a9d-9132-6a7b8c9d0e11");

            // Reservations
            public static readonly Guid Standard =
                new("a1f2d3c4-5b6e-4789-9abc-0d1e2f3a4b55");

            public static readonly Guid Deluxe =
                new("c2b3a4d5-6e7f-4890-abcd-1e2f3a4b5c66");

            // Rooms
            public static readonly Guid Room101 =
                new("f4e5d6c7-8091-4bcd-cdef-3a4b5c6d7e88");

            public static readonly Guid Room102 =
                new("0182f3e4-9a0b-4cde-def0-4b5c6d7e8f99");

            public static readonly Guid Room201 =
                new("1293a4b5-0c1d-4ef0-0abc-5c6d7e8f90aa");

            // Users
            public static readonly string AdminUser =
                "5637e8f9-4051-4243-4ef0-9011223344ee";

            public static readonly string FrontDeskUser =
                "6748f901-5162-4354-5f01-1122334455ff";
        }

        private static void SeedHotels(this ModelBuilder builder)
        {
            builder.Entity<Hotel>().HasData(
                new Hotel
                {
                    Id = SeedIds.MainHotel,
                    Name = "MainHotel",
                    Rating = 5,
                    Country = "Georgia",
                    City = "Batumi",
                    Address = "There"
                },
                new Hotel
                {
                    Id = SeedIds.DowntownHotel,
                    Name = "DowntownHotel",
                    Rating = 4,
                    Country = "Georgia",
                    City = "Batumi",
                    Address = "There"
                }
            );
        }

        private static void SeedRooms(this ModelBuilder builder)
        {
            builder.Entity<Room>().HasData(
                new Room
                {
                    Id = SeedIds.Room101,
                    Name = "101",
                    Price = 100.00m,
                    HotelId = SeedIds.MainHotel
                },
                new Room
                {
                    Id = SeedIds.Room102,
                    Name = "102",
                    Price = 120.00m,
                    HotelId = SeedIds.MainHotel
                },
                new Room
                {
                    Id = SeedIds.Room201,
                    Name = "201",
                    Price = 150.00m,
                    HotelId = SeedIds.DowntownHotel
                }
            );
        }

        private static void SeedUsers(this ModelBuilder builder)
        {
            builder.Entity<ApplicationUser>().HasData(
                new ApplicationUser
                {
                    Id = SeedIds.AdminUser,
                    UserName = "admin@local",
                    FirstName = "John",
                    LastName = "Doe",
                    NormalizedUserName = "ADMIN@LOCAL",
                    Email = "admin@local",
                    NormalizedEmail = "ADMIN@LOCAL",
                    EmailConfirmed = true,
                    PhoneNumber = "0000000000",
                    PhoneNumberConfirmed = false,
                    LockoutEnabled = false,
                    AccessFailedCount = 0,
                    Balance = 1000,

                    SecurityStamp = "11111111-1111-1111-1111-111111111111",
                    ConcurrencyStamp = "22222222-2222-2222-2222-222222222222"
                },
                new ApplicationUser
                {
                    Id = SeedIds.FrontDeskUser,
                    UserName = "frontdesk@local",
                    FirstName = "Johnny",
                    LastName = "Donny",
                    NormalizedUserName = "FRONTDESK@LOCAL",
                    Email = "frontdesk@local",
                    NormalizedEmail = "FRONTDESK@LOCAL",
                    EmailConfirmed = true,
                    PhoneNumber = "0000000001",
                    PhoneNumberConfirmed = false,
                    LockoutEnabled = false,
                    AccessFailedCount = 0,
                    Balance = 1000,
                    

                    SecurityStamp = "33333333-3333-3333-3333-333333333333",
                    ConcurrencyStamp = "44444444-4444-4444-4444-444444444444"
                }
            );
        }

        private static void SeedManagers(this ModelBuilder builder)
        {
            builder.Entity<ManagerHotel>().HasData(
                new ManagerHotel
                {
                    UserId = SeedIds.AdminUser,
                    HotelId = SeedIds.MainHotel
                },
                new ManagerHotel
                {
                    UserId = SeedIds.FrontDeskUser,
                    HotelId = SeedIds.DowntownHotel
                }
            );
        }

        private static void SeedReservations(this ModelBuilder builder)
        {
            builder.Entity<Reservation>().HasData(
                new Reservation
                {
                    Id = SeedIds.Standard,
                    CheckInDate = new DateTime(2030, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                    CheckOutDate = new DateTime(2030, 1, 12, 0, 0, 0, DateTimeKind.Utc),
                    GuestUserId = SeedIds.AdminUser
                },
                new Reservation
                {
                    Id = SeedIds.Deluxe,
                    CheckInDate = new DateTime(2030, 1, 4, 0, 0, 0, DateTimeKind.Utc),
                    CheckOutDate = new DateTime(2030, 1, 16, 0, 0, 0, DateTimeKind.Utc),
                    GuestUserId = SeedIds.FrontDeskUser
                }
            );
        }
    }
}