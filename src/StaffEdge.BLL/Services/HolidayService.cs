using StaffEdge.BLL.DTO;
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
    public class HolidayService : IHolidayService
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
                var reciveddata = new Holiday
                {
                    Name = holidayDto.Name,
                    DateStart = holidayDto.DateStart,
                    DateEnd = holidayDto.DateEnd,
                };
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
                DateStart = h.DateStart,
                DateEnd = h.DateEnd,
                IsActive = h.IsActive,
                Id = h.Id
            });
        }

        public async Task<HolidayDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var data = await _holidayRepository.Get(data => data.Id == id);
            return new  HolidayDto { 
            Name = data.Name,
            DateStart = data.DateStart,
            DateEnd = data.DateEnd,
            IsActive = data.IsActive,
            Id = data.Id
            } ;
        }
        public async Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            var data = await _holidayRepository.Get(data => data.Id == id);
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


        public async Task<bool> UpdateAsync(int id, HolidayDto updateGenderDto, CancellationToken cancellationToken = default)
        {
            var data = await _holidayRepository.Get(data => data.Id == id);

            if (data == null) return false;
            return true;
 
        }


      

    }
}
