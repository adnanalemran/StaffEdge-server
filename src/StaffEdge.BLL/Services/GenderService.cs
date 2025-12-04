using StaffEdge.BLL.DTO;
using StaffEdge.BLL.Interface;
using StaffEdge.DAL.Domain;
using StaffEdge.DAL.Interface;
using System.Threading;
using System.Linq;

namespace StaffEdge.BLL.Services
{
    public class GenderService : IGenderService
    {
        private readonly IGenderRepository _genderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GenderService(IGenderRepository genderRepository, IUnitOfWork unitOfWork)
        {
            _genderRepository = genderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<GenderDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var genders = await _genderRepository.GetAll();
            return genders.Select(MapToDto);
        }

        public async Task<GenderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var gender = await _genderRepository.Get( gender => gender.Id == id);
            return gender == null ? null : MapToDto(gender);
        }

        public async Task<bool> CreateAsync(CreateGenderDto createGenderDto, CancellationToken cancellationToken = default)
        {
            try
            {
                var gender = new Gender
                {
                    Name = createGenderDto.Name,
                    IsActive = createGenderDto.IsActive
                };

                await _genderRepository.Create(gender);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(int id, UpdateGenderDto updateGenderDto, CancellationToken cancellationToken = default)
        {
            var gender = await _genderRepository.Get(gender => gender.Id == id);
            if (gender == null) return false;

            if (!string.IsNullOrEmpty(updateGenderDto.Name)) gender.Name = updateGenderDto.Name;
            if (updateGenderDto.IsActive.HasValue) gender.IsActive = updateGenderDto.IsActive.Value;

            await _genderRepository.UpdateAsync(gender, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var gender = await _genderRepository.Get(gender => gender.Id == id);
            if (gender == null) return false;
            await _genderRepository.Remove(gender);
            return true;
        }
        public async Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            var gender =await _genderRepository.Get(gender => gender.Id == id);

           
            if (gender.IsActive == true)
            {
                gender.IsActive = false;
            }
            else
            {
                gender.IsActive = true;
            }
                 
            await _genderRepository.UpdateAsync(gender, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        



        private static GenderDto MapToDto(Gender gender)
        {
            return new GenderDto
            {
                Id = gender.Id,
                Name = gender.Name,
                IsActive = gender.IsActive
            };
        }
    }
}
