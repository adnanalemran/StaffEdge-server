using StaffEdge.BLL.DTO;
using StaffEdge.BLL.Interface;
using StaffEdge.DAL.Domain;
using StaffEdge.DAL.Interface;
using StaffEdge.DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StaffEdge.BLL.Services
{
    public class HolidayService : IHolydayService
    {
        private readonly IHolidayRepository _holidayRepository;
        private readonly IUnitOfWork _unitOfWork;

      public HolidayService(IHolidayRepository holidayRepository , IUnitOfWork unitOfWork)
        {
            _holidayRepository = holidayRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> CreateAsync(HolidayDto holidayDto, CancellationToken cancellationToken = default)
        {
            try
            {
                var holiday = new Holiday
                {
                    Name = holidayDto.Name,
                    Date = holidayDto.Date,
                    Description = holidayDto.Description,
                    IsActive = holidayDto.IsActive
                };

                await _holidayRepository.Create(holiday);

                // Ensure the DTO reflects the created entity (e.g., generated Id, default flags)
                holidayDto.Id = holiday.Id;
                holidayDto.IsActive = holiday.IsActive;

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

       
        public async Task<IEnumerable<HolidayDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var data = await _holidayRepository.GetAll();
            return data.Select(h => new HolidayDto
            {
                Name = h.Name,
                Date = h.Date,
                Description = h.Description,
                IsActive = h.IsActive,
                Id = h.Id
            });
        }

        public async Task<HolidayDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var data = await _holidayRepository.Get(data => data.Id == id);
            if (data == null) return null;

            return new  HolidayDto { 
                Name = data.Name,
                Date = data.Date,
                Description = data.Description,
                IsActive = data.IsActive,
                Id = data.Id
            };
        }
        public async Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            var data = await _holidayRepository.Get(data => data.Id == id);
            if (data == null) return false;

            if (data.IsActive == true)
            {
                data.IsActive = false;
            }
            else
            {
                data.IsActive = true;
            }
            await _holidayRepository.UpdateAsync(data, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var data = await _holidayRepository.Get(data => data.Id == id);
            if (data == null) return false;
            await _holidayRepository.Remove(data);
            return true;
        }


        public async Task<bool> UpdateAsync(int id, HolidayDto holidayDto, CancellationToken cancellationToken = default)
        {
            var data = await _holidayRepository.Get(data => data.Id == id);

            if (data == null) return false;

            // Full update based on incoming DTO
            data.Name = holidayDto.Name;
            data.Date = holidayDto.Date;
            data.Description = holidayDto.Description;
            data.IsActive = holidayDto.IsActive;

            await _holidayRepository.UpdateAsync(data, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
 
        }


      

    }
}
