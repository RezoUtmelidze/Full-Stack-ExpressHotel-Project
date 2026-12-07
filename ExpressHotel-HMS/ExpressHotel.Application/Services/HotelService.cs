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
using System.Runtime.InteropServices;
using System.Text;

namespace ExpressHotel.Application.Services
{
    public class HotelService : IHotelService
    {
        private readonly IHotelRepository _hotelRepository;
        private readonly IMapper _mapper;
        public HotelService(IHotelRepository hotelRepository, IMapper mapper)
        {
            _hotelRepository = hotelRepository;
            _mapper = mapper;
        }
        public async Task<Guid> CreateAsync(DtoHotelForCreating model)
        {
            if (model == null)
                throw new BadRequestException("Model for creating is required");
            if (!string.IsNullOrWhiteSpace(model.Name) && model.Name.Length > 50)
                throw new BadRequestException("Model's name exceeds maximum length of 50");
            if (model.Rating > 5 || model.Rating < 1)
                throw new BadRequestException("Model's rating can't be out of standard rating range (1-5)");
            if (!string.IsNullOrWhiteSpace(model.Country) && model.Country.Length > 255)
                throw new BadRequestException("Model's country name exceeds maximum length of 255");
            if (!string.IsNullOrWhiteSpace(model.City) && model.City.Length > 255)
                throw new BadRequestException("Model's city name exceeds maximum length of 255");
            if (!string.IsNullOrWhiteSpace(model.Address) && model.Address.Length > 100)
                throw new BadRequestException("Model's address exceeds maximum length of 100");
            var hotel = _mapper.Map<Hotel>(model);
            await _hotelRepository.AddAsync(hotel);
            await _hotelRepository.SaveAsync();
            return hotel.Id;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var hotel = await GetHelperAsync(id);
            if (hotel.Rooms.Any(r => 
            r.ReservationRooms != null && r.ReservationRooms.Any(rm => 
            rm.Reservation.CheckInDate < DateTime.UtcNow && 
            rm.Reservation.CheckOutDate > DateTime.UtcNow)))
                throw new BadRequestException("Hotel has an active reservation(s)");
            _hotelRepository.Remove(hotel);
            await _hotelRepository.SaveAsync();
            return true;
        }

        public async Task<DtoFrontResponse<DtoHotel>> GetAllAsync(DtoFrontRequest request)
        {
            Expression<Func<Hotel, object>> orderBy = request.SortBy?.ToLower() switch
            {
                "country" => h => h.Country,
                "city" => h => h.City,
                "address" => h => h.Address,
                _ => h => h.Id
            };

            var hotels = await _hotelRepository.GetAllAsync(
                orderBy: orderBy,
                ascending: request.Ascending,
                pageNumber: request.PageNumber,
                pageSize: request.PageSize
                );

            if (!hotels.Items.Any())
                return new DtoFrontResponse<DtoHotel>
                {
                    Items = Enumerable.Empty<DtoHotel>(),
                    TotalCount = 0,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };

            var response = _mapper.Map<IEnumerable<DtoHotel>>(hotels.Items);
            return new DtoFrontResponse<DtoHotel>
            {
                Items = response,
                TotalCount = hotels.Quantity,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        public async Task<List<DtoHotel>> GetHotelsByLocation(Location location)
        {
            Expression<Func<Hotel, bool>> filterRequest = h => (
                (string.IsNullOrWhiteSpace(location.Country) || h.Country.Contains(location.Country.ToLower())) ||
                (string.IsNullOrWhiteSpace(location.City) || h.City.Contains(location.City.ToLower())) ||
                (string.IsNullOrWhiteSpace(location.Adress) || h.Address.Contains(location.Adress.ToLower())));

            var hotels = await _hotelRepository.GetAllAsync(
                filter: filterRequest,
                orderBy: h => h.Id,
                ascending: true,
                pageNumber: 1,
                pageSize: 5
                );

            if (!hotels.Items.Any())
                return new List<DtoHotel>();

            var response = _mapper.Map<IEnumerable<DtoHotel>>(hotels.Items);
            return response.ToList();
        }

        public async Task<DtoHotel> GetAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadRequestException("Id is required");
            var hotel = await GetHelperAsync(id);
            var dtoHotel = _mapper.Map<DtoHotel>(hotel);
            return dtoHotel;
        }

        public async Task<DtoRoomForGetting> GetRoomFromHotelAsync(Guid hotelId, Guid roomId)
        {
            if (hotelId == Guid.Empty || roomId == Guid.Empty)
                throw new BadRequestException("Both ids are required");
            var hotel = await _hotelRepository.GetAsync(h => h.Id == hotelId);
            if (hotel == null)
                throw new NotFoundException("Hotel not found");
            var room = hotel.Rooms.FirstOrDefault(r => r.Id == roomId);
            if (room == null)
                throw new NotFoundException("Specified room not found in the hotel");
            var dtoRoom = _mapper.Map<DtoRoomForGetting>(room);
            return dtoRoom;
        }

        public async Task UpdateAsync(DtoHotelForUpdating model)
        {
            if (model == null)
                throw new BadRequestException("Model for Updating is required");
            var hotel = await GetHelperAsync(model.Id);
            if (!string.IsNullOrWhiteSpace(model.Name) && model.Name.Length > 50)
                throw new BadRequestException("Model's name exceeds maximum length of 50");
            if (model.Rating > 5 || model.Rating < 1)
                throw new BadRequestException("Model's rating can't be out of standard rating range (1-5)");
            if (model.Address.Length > 255)
                throw new BadRequestException("Model's address exceeds maximum length of 100");
            _mapper.Map(model, hotel);
            _hotelRepository.Update(hotel);
            await _hotelRepository.SaveAsync();
        }

        #region HELPERS
        private async Task<Hotel> GetHelperAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadRequestException("Hotel id is required");
            var hotel = await _hotelRepository.GetAsync(h => h.Id == id);
            if (hotel is null)
                throw new NotFoundException("Hotel not found");
            return hotel;
        }
        #endregion
    }
}
