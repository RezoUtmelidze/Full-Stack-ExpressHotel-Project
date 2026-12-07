using AutoMapper;
using ExpressHotel.Application.Contracts.RepositoryContracts;
using ExpressHotel.Application.Contracts.ServiceContracts;
using ExpressHotel.Application.Contracts.ServiceContracts.Security;
using ExpressHotel.Application.Exceptions;
using ExpressHotel.Application.Models.Hotel;
using ExpressHotel.Application.Models.Reservation;
using ExpressHotel.Application.Models.Wrappings;
using ExpressHotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net;
using System.Text;

namespace ExpressHotel.Application.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IReservationRoomRepository _reservationRoomRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IWalletService _walletService;
        private readonly IMapper _mapper;
        public ReservationService(
            IReservationRepository reservationRepository,
            IReservationRoomRepository reservationRoomRepository,
            IRoomRepository roomRepository,
            IWalletService walletService,
            IMapper mapper)
        {
            _reservationRepository = reservationRepository;
            _reservationRoomRepository = reservationRoomRepository;
            _roomRepository = roomRepository;
            _walletService = walletService;
            _mapper = mapper;
        }

        public async Task<Guid> CreateAsync(DtoBookingRequest model)
        {
            if (model == null)
                throw new BadRequestException("Model is required");
            if (string.IsNullOrEmpty(model.GuestUserId))
                throw new BadRequestException("UserId is required");
            if (model.RoomIds == null || model.RoomIds.Any(id => id == Guid.Empty))
                throw new BadRequestException("Room Id(s) is(are) required");
            if (model.CheckOutDate <= model.CheckInDate || model.CheckInDate < DateTime.UtcNow.Date)
                throw new BadRequestException("Dates don't match reservation date standards");

            var rooms = await _roomRepository.GetByIdsWithReservations(model.RoomIds);
            if (rooms.Count() != model.RoomIds.Count())
                throw new NotFoundException("Room(s) not found");

            decimal totalSum = rooms.Sum(r => r.Price * model.Nights);

            if (await _walletService.IsOverBudgetOfUserAsync(model.GuestUserId, totalSum))
                throw new ForbiddenException("Total sum is over user's budget");
            
            foreach(var room in rooms)
            {
                bool isOverlaping = room.ReservationRooms.Any(rm => rm.Reservation.CheckInDate < model.CheckOutDate &&
                rm.Reservation.CheckOutDate > model.CheckInDate);
                if (isOverlaping)
                    throw new BadRequestException("Can't reserve none existent or already reserved room");
            }
            var reservation = _mapper.Map<Reservation>(model);
            await _reservationRepository.AddAsync(reservation);
            await _reservationRepository.SaveAsync();
            foreach (var id in model.RoomIds)
            {
                await _reservationRoomRepository.AddAsync(
                    new ReservationRoom()
                    {
                        ReservationId = reservation.Id,
                        RoomId = id,
                    });
            }
            await _reservationRoomRepository.SaveAsync();
            return reservation.Id;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadRequestException("Id is required");
            var reservation = await _reservationRepository.GetAsync(r => r.Id == id);
            if (reservation == null)
                throw new NotFoundException("Reservation not found");
            var (reservationRooms, _) = await _reservationRoomRepository.GetAllAsync(rm => rm.ReservationId == id);
            if (!reservationRooms.Any())
                throw new InternalInvariantException("ReservationRooms not found while Reservation entity exists");
            _reservationRoomRepository.RemoveRange(reservationRooms);
            _reservationRepository.Remove(reservation);
            await _reservationRoomRepository.SaveAsync();
            await _reservationRepository.SaveAsync();
            return true;
        }

        public async Task<DtoFrontResponse<DtoReservationForGetting>> GetAllAsync(DtoFrontRequest request)
        {
            Expression<Func<Reservation, object>> orderBy = request.SortBy?.ToLower() switch
            {
                "checkindate" => r => r.CheckInDate,
                "checkoutdate" => r => r.CheckOutDate,
                _ => r => r.Id
            };

            var reservations = await _reservationRepository.GetAllAsync(
                orderBy: orderBy,
                ascending: request.Ascending,
                pageNumber: request.PageNumber,
                pageSize: request.PageSize
                );

            if (!reservations.Items.Any())
                return new DtoFrontResponse<DtoReservationForGetting>
                {
                    Items = Enumerable.Empty<DtoReservationForGetting>(),
                    TotalCount = 0,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };

            var response = _mapper.Map<IEnumerable<DtoReservationForGetting>>(reservations);
            return new DtoFrontResponse<DtoReservationForGetting>
            {
                Items = response,
                TotalCount = reservations.Quantity,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        public async Task<DtoReservationForGetting> GetAsync(Guid id)
        {
            var reservation = await GetHelperAsync(id);
            var dtoReservation = _mapper.Map<DtoReservationForGetting>(reservation);
            return dtoReservation;
        }

        public async Task<DtoFrontResponse<DtoReservationForGetting>> GetAllByDateAsync(DtoFrontRequest request, DateTime? checkIn, DateTime? checkOut = null)
        {
            if (checkIn == null && checkOut == null)
                throw new BadRequestException("It is required to have at least one of the dates");
            if (checkIn != null && checkOut != null && checkIn >= checkOut)
                throw new BadRequestException("CheckOut date can't be less than CheckIn date");
            Expression<Func<Reservation, object>> orderBy = request.SortBy?.ToLower() switch
            {
                "checkindate" => r => r.CheckInDate,
                "checkoutdate" => r => r.CheckOutDate,
                _ => r => r.Id
            };
            var reservations = await _reservationRepository.GetAllAsync(
                orderBy: orderBy,
                filter: r => (checkIn == null || r.CheckInDate == checkIn) && 
                (checkOut == null || r.CheckOutDate == checkOut),
                ascending: request.Ascending,
                pageNumber: request.PageNumber,
                pageSize: request.PageSize
                );
            if (!reservations.Items.Any())
                throw new NotFoundException("Reservations not found");
            var response = _mapper.Map<IEnumerable<DtoReservationForGetting>>(reservations.Items);
            return new DtoFrontResponse<DtoReservationForGetting>()
            {
                Items = response,
                TotalCount = reservations.Quantity,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        public async Task<DtoFrontResponse<DtoReservationForGetting>> GetAllByGuestAsync(DtoFrontRequest request, string guestUserId)
        {
            if (string.IsNullOrWhiteSpace(guestUserId))
                throw new BadRequestException("UserId is required");
            Expression<Func<Reservation, object>> orderBy = request.SortBy?.ToLower() switch
            {
                "checkindate" => r => r.CheckInDate,
                "checkoutdate" => r => r.CheckOutDate,
                _ => r => r.Id
            };
            var reservations = await _reservationRepository.GetAllAsync(
                orderBy: orderBy,
                filter: r => r.GuestUserId == guestUserId,
                ascending: request.Ascending,
                pageNumber: request.PageNumber,
                pageSize: request.PageSize
                );
            if (!reservations.Items.Any())
                throw new NotFoundException("Reservations not found");
            var response = _mapper.Map<IEnumerable<DtoReservationForGetting>>(reservations.Items);
            return new DtoFrontResponse<DtoReservationForGetting>()
            {
                Items = response,
                TotalCount = reservations.Quantity,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        public async Task<DtoFrontResponse<DtoReservationForGetting>> GetAllByHotelAsync(DtoFrontRequest request, Guid hotelId)
        {
            if (hotelId == Guid.Empty)
                throw new BadRequestException("Id is required");
            Expression<Func<ReservationRoom, object>> orderBy = request.SortBy?.ToLower() switch
            {
                "checkindate" => rm => rm.Reservation.CheckInDate,
                "checkoutdate" => rm => rm.Reservation.CheckOutDate,
                _ => rm => rm.Reservation.Id
            };
            var reservationRooms = await _reservationRoomRepository.GetAllAsync(
                orderBy: orderBy,
                filter: r => r.Room.HotelId == hotelId,
                ascending: request.Ascending,
                pageNumber: request.PageNumber,
                pageSize: request.PageSize
                );
            if (!reservationRooms.Items.Any())
                throw new NotFoundException("Reservations not found");
            var reservations = reservationRooms.Items.Select(rm => rm.Reservation);
            var response = _mapper.Map<IEnumerable<DtoReservationForGetting>>(reservations);
            return new DtoFrontResponse<DtoReservationForGetting>()
            {
                Items = response,
                TotalCount = reservationRooms.Quantity,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        public async Task<DtoFrontResponse<DtoReservationForGetting>> GetAllByRoomAsync(DtoFrontRequest request, Guid roomId)
        {
            if (roomId == Guid.Empty)
                throw new BadRequestException("Id is required");
            Expression<Func<ReservationRoom, object>> orderBy = request.SortBy?.ToLower() switch
            {
                "checkindate" => rm => rm.Reservation.CheckInDate,
                "checkoutdate" => rm => rm.Reservation.CheckOutDate,
                _ => rm => rm.Reservation.Id
            };
            var reservationRooms = await _reservationRoomRepository.GetAllAsync(
                orderBy: orderBy,
                filter: r => r.Room.Id == roomId,
                ascending: request.Ascending,
                pageNumber: request.PageNumber,
                pageSize: request.PageSize
                );
            if (!reservationRooms.Items.Any())
                throw new NotFoundException("Reservations not found");
            var reservations = reservationRooms.Items.Select(rm => rm.Reservation);
            var response = _mapper.Map<IEnumerable<DtoReservationForGetting>>(reservations);
            return new DtoFrontResponse<DtoReservationForGetting>()
            {
                Items = response,
                TotalCount = reservationRooms.Quantity,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        public async Task UpdateAsync(DtoReservationForUpdating model)
        {
            if (model == null)
                throw new BadRequestException("Model is required");
            if (model.CheckInDate >= model.CheckOutDate)
                throw new BadRequestException("Checkin date can't exceed or be equal to CheckOut date");
            var reservation = await GetHelperAsync(model.Id);
            if (reservation == null)
                throw new NotFoundException("Reservation not found");
            foreach (var reservationRoom in reservation.ReservationRooms)
            {
                var room = reservationRoom.Room;
                bool isOverlaping = await _reservationRoomRepository.ExistsAsync(rm => 
                    rm.RoomId == room.Id &&
                    rm.Reservation.Id != model.Id &&
                    rm.Reservation.CheckInDate < model.CheckOutDate &&
                    rm.Reservation.CheckOutDate > model.CheckInDate
                    );
                if (isOverlaping)
                    throw new BadRequestException("Cannot apply update that will cause reservation overlapping");
            }
            _mapper.Map(model, reservation);
            _reservationRepository.Update(reservation);
            await _reservationRepository.SaveAsync();
        }

        #region HELPERS
        private async Task<Reservation> GetHelperAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadRequestException("Reservation id is required");
            var reservation = await _reservationRepository.GetAsync(r => r.Id == id);
            if (reservation is null)
                throw new NotFoundException("Reservation not found");
            return reservation;
        }
        #endregion
    }
}
