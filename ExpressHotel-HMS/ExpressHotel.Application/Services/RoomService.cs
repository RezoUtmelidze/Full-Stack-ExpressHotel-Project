using AutoMapper;
using ExpressHotel.Application.Contracts.RepositoryContracts;
using ExpressHotel.Application.Contracts.ServiceContracts;
using ExpressHotel.Application.Exceptions;
using ExpressHotel.Application.Models.Hotel;
using ExpressHotel.Application.Models.Room;
using ExpressHotel.Application.Models.Wrappings;
using ExpressHotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ExpressHotel.Application.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IHotelRepository _hotelRepository;
        private readonly IMapper _mapper;
        public RoomService(IRoomRepository roomRepository, IHotelRepository hotelRepository, IMapper mapper)
        {
            _roomRepository = roomRepository;
            _hotelRepository = hotelRepository;
            _mapper = mapper;
        }
        public async Task<Guid> CreateAsync(DtoRoomForCreating model)
        {
            if (model == null)
                throw new BadRequestException("Model is required");
            if (model.Name.Length > 100)
                throw new BadRequestException("Room's name exceeds maximum length of 100");
            if (model.Price <= 0)
                throw new BadRequestException("Room's price doesn't match price standards");
            if (!await _hotelRepository.ExistsAsync(h => h.Id == model.HotelId))
                throw new BadRequestException("Room cannot be part of none existant hotel");
            var room = _mapper.Map<Room>(model);
            await _roomRepository.AddAsync(room);
            await _roomRepository.SaveAsync();
            return room.Id;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadRequestException("Room id is required");
            var room = await _roomRepository.GetAsync(r => r.Id == id, include: r => r.ReservationRooms);
            if (room == null)
                throw new NotFoundException("Room not found");
            if (room.ReservationRooms.Any(rm => rm.Reservation?.CheckOutDate > DateTime.UtcNow))
                throw new BadRequestException("Room has active or future reservation(s)");
            _roomRepository.Remove(room);
            await _roomRepository.SaveAsync();
            return true;
        }

        public async Task<DtoFrontResponse<DtoRoomForGetting>> GetAllAsync(DtoFrontRequest request)
        {
            Expression<Func<Room, object>> orderBy = request.SortBy?.ToLower() switch
            {
                "id" => room => room.Id,
                "price" => room => room.Price,
                "hotelid" => room => room.HotelId,
                _ => room => room.Id
            };

            var rooms = await _roomRepository.GetAllAsync(
                ascending: request.Ascending,
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                orderBy: orderBy
                );
            if (!rooms.Items.Any())
                return new DtoFrontResponse<DtoRoomForGetting>()
                {
                    Items = Enumerable.Empty<DtoRoomForGetting>(),
                    TotalCount = 0,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            var response = _mapper.Map<IEnumerable<DtoRoomForGetting>>(rooms.Items);
            return new DtoFrontResponse<DtoRoomForGetting>
            {
                Items = response,
                TotalCount = rooms.Quantity,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        public async Task<DtoFrontResponse<DtoRoomForGetting>> GetAllFilteredRoomsAsync(DtoRoomFilter filter) 
        { 
            var response = await GetAllRoomsByFilter(filter);

            return response;
        }

        public async Task<DtoRoomForGetting> GetAsync(Guid id)
        {
            var room = await GetHelperAsync(id);
            var dtoRoom = _mapper.Map<DtoRoomForGetting>(room);
            return dtoRoom;
        }

        public async Task UpdateAsync(DtoRoomForUpdating model)
        {
            if (model == null)
                throw new BadRequestException("Model for creating is required");
            var room = await GetHelperAsync(model.Id);
            if (model == null)
                throw new BadRequestException("Model is required");
            if (model.Name is not null && model.Name.Length > 100)
                throw new BadRequestException("Room's name exceeds maximum length of 100");
            if (model.Price <= 0)
                throw new BadRequestException("Room's price doesn't match price standards");
            _mapper.Map(model, room);
            _roomRepository.Update(room);
            await _roomRepository.SaveAsync();
        }

        public async Task<DtoRoomForGetting> GetRoomUsingHotelId(Guid hotelId, Expression<Func<Room, bool>> predicate)
        {
            if (hotelId == Guid.Empty || predicate == null)
                throw new BadRequestException("Parameters are required");
            var rooms = await _roomRepository.GetByHotelId(hotelId);
            if (rooms == null)
                throw new NotFoundException("Rooms not found");
            var room = rooms.AsQueryable().Where(predicate);
            if (room == null)
                throw new NotFoundException("Room not found");
            var dtoRoom = _mapper.Map<DtoRoomForGetting>(room);
            return dtoRoom;
        }

        public async Task<List<DtoRoomForGetting>> GetRoomsByHotelId(Guid hotelId)
        {
            if (hotelId == Guid.Empty)
                throw new BadRequestException("Hotel ID is required");

            var rooms = await _roomRepository.GetByHotelId(hotelId);

            if (rooms == null || !rooms.Any())
                throw new NotFoundException("Rooms not found");

            var dtoRooms = _mapper.Map<List<DtoRoomForGetting>>(rooms);

            return dtoRooms;
        }

        #region HELPERS
        private async Task<Room> GetHelperAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadRequestException("Room id is required");
            var room = await _roomRepository.GetAsync(h => h.Id == id);
            if (room is null)
                throw new NotFoundException("Room not found");
            return room;
        }

        private async Task<DtoFrontResponse<DtoRoomForGetting>> GetAllRoomsByFilter(DtoRoomFilter filter)
        {
            var now = DateTime.UtcNow;
            Expression<Func<Room, bool>> filterRequest = r => (
            string.IsNullOrWhiteSpace(filter.HotelCity) || r.Hotel.City.ToLower().Contains(filter.HotelCity.ToLower())) && 
            (string.IsNullOrWhiteSpace(filter.HotelAddress) || r.Hotel.Address.ToLower().Contains(filter.HotelAddress.ToLower())) &&
            (string.IsNullOrWhiteSpace(filter.HotelCountry) || r.Hotel.Country.ToLower().Contains(filter.HotelCountry.ToLower())) &&
            (filter.From.HasValue || r.Price >= filter.From) &&
            (filter.To.HasValue || r.Price <= filter.To) &&
            (!filter.HotelRating.HasValue || r.Hotel.Rating == filter.HotelRating) &&
            (!filter.Avaliable || !r.ReservationRooms.Any(rm =>
             rm.Reservation.CheckInDate <= now &&
             rm.Reservation.CheckOutDate > now));

            var rooms = await _roomRepository.GetAllAsync(
                filter: filterRequest,
                ascending: filter.FrontRequest.Ascending,
                pageNumber: filter.FrontRequest.PageNumber,
                pageSize: filter.FrontRequest.PageSize,
                includes: r => r.ReservationRooms,
                orderBy: r => filter.HotelRating.HasValue ? r.Hotel.Rating : r.Id
                );
            if (!rooms.Items.Any())
                return new DtoFrontResponse<DtoRoomForGetting>()
                {
                    Items = Enumerable.Empty<DtoRoomForGetting>(),
                    TotalCount = 0,
                    PageNumber = filter.FrontRequest.PageNumber,
                    PageSize = filter.FrontRequest.PageSize
                };
            var response = _mapper.Map<IEnumerable<DtoRoomForGetting>>(rooms.Items);
            return new DtoFrontResponse<DtoRoomForGetting>
            {
                Items = response,
                TotalCount = rooms.Quantity,
                PageNumber = filter.FrontRequest.PageNumber,
                PageSize = filter.FrontRequest.PageSize
            };
        }
        #endregion
    }
}
