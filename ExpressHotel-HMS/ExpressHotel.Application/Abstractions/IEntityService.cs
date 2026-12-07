using ExpressHotel.Application.Models.Wrappings;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Abstractions
{
    public interface IEntityService<DtoTForGetting, DtoTForCreating, DtoTForUpdating>
    where DtoTForGetting : class
    where DtoTForCreating : class
    where DtoTForUpdating : class
    {
        Task<DtoFrontResponse<DtoTForGetting>> GetAllAsync(DtoFrontRequest request);
        Task<DtoTForGetting> GetAsync(Guid id);
        Task<Guid> CreateAsync(DtoTForCreating model);
        Task<bool> DeleteAsync(Guid id);
        Task UpdateAsync(DtoTForUpdating model);
    }
}
