using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using ServerSide.DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    public class HolidayService : BaseService<Holiday>, IHolydayService
    {
        private readonly IHolidayRepository _holidayRepository;

        public HolidayService(IHolidayRepository holidayRepository, IUnitOfWork unitOfWork)
            : base(holidayRepository, unitOfWork)
        {
            _holidayRepository = holidayRepository;
        }

        protected override Expression<Func<Holiday, bool>> GetIdFilterExpression(int id)
            => holiday => holiday.Id == id;

        public async Task<bool> CreateAsync(HolidayDto holidayDto, CancellationToken cancellationToken = default)
        {
            var holiday = new Holiday
            {
                Name = holidayDto.Name,
                Date = holidayDto.Date,
                Description = holidayDto.Description,
                IsActive = holidayDto.IsActive
            };

            var result = await CreateEntityAsync(holiday, cancellationToken);
            
            if (result)
            {
                holidayDto.Id = holiday.Id;
                holidayDto.IsActive = holiday.IsActive;
            }

            return result;
        }

        public async Task<IEnumerable<HolidayDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var data = await GetAllEntitiesAsync();
            return data.Select(MapToDto);
        }

        public async Task<HolidayDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var data = await GetEntityByIdAsync(id);
            return data == null ? null : MapToDto(data);
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            return await TogglePropertyAsync(id, data => data.IsActive = !data.IsActive, cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var data = await GetEntityByIdAsync(id);
            if (data == null) return false;
            return await DeleteEntityAsync(data, cancellationToken);
        }

        public async Task<bool> UpdateAsync(int id, HolidayDto holidayDto, CancellationToken cancellationToken = default)
        {
            var data = await GetEntityByIdAsync(id);
            if (data == null) return false;

            data.Name = holidayDto.Name;
            data.Date = holidayDto.Date;
            data.Description = holidayDto.Description;
            data.IsActive = holidayDto.IsActive;

            return await UpdateEntityAsync(data, cancellationToken);
        }

        private static HolidayDto MapToDto(Holiday holiday)
        {
            return new HolidayDto
            {
                Id = holiday.Id,
                Name = holiday.Name,
                Date = holiday.Date,
                Description = holiday.Description,
                IsActive = holiday.IsActive
            };
        }
    }
}

