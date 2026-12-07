using AutoMapper;
using ExpressHotel.Application.Models.Hotel;
using ExpressHotel.Application.Models.Identity;
using ExpressHotel.Application.Models.Reservation;
using ExpressHotel.Application.Models.ReservationRoom;
using ExpressHotel.Application.Models.Room;
using ExpressHotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace ExpressHotel.Application.Mappers
{
    public class AutoMapperConfig : Profile
    {
        public AutoMapperConfig()
        {
            CreateMap<Hotel, DtoHotel>()
                .ForMember(dest => dest.DtoRooms, opt => opt.MapFrom(src => src.Rooms))
                .ReverseMap();

            CreateMap<Hotel, DtoHotelForCreating>().ReverseMap();

            CreateMap<Reservation, DtoReservationForGetting>()
                .ForMember(dest => dest.DtoReservationRooms, opt => opt.MapFrom(src => src.ReservationRooms))
                .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.ReservationRooms != null && src.ReservationRooms.Any() ? (Guid?)src.ReservationRooms.First().RoomId : null))
                .ForMember(dest => dest.HotelId, opt => opt.MapFrom(src => src.ReservationRooms != null && src.ReservationRooms.Any() ? src.ReservationRooms.First().Room.HotelId : null))
                .ReverseMap();

            
            CreateMap<DtoReservationForCreating, Reservation>()
                .ForMember(dest => dest.ReservationRooms, opt => opt.Ignore());

            CreateMap<ReservationRoom, DtoReservationRoom>()
                .ConstructUsing(rr => new DtoReservationRoom(rr.ReservationId, rr.RoomId));

            CreateMap<Room, DtoRoomForGetting>()
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => new SqlMoney(src.Price)))
                .ForMember(dest => dest.DtoReservations, opt => opt.MapFrom(src => src.ReservationRooms != null ? src.ReservationRooms.Select(rr => rr.Reservation) : Enumerable.Empty<Reservation>()))
                .ForMember(dest => dest.Hotel, opt => opt.MapFrom(src => src.Hotel));

            CreateMap<DtoRoomForCreating, Room>().ReverseMap();

            CreateMap<DtoRoomForUpdating, Room>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<DtoHotelForUpdating, Hotel>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<DtoRegistrationRequest, Guest>().ReverseMap();

            CreateMap<DtoRegistrationRequest, ManagerHotel>().ReverseMap();
        }
    }
}