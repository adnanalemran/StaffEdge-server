using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System.Threading;
using System.Linq;
using System.Linq.Expressions;
using System;

namespace ServerSide.BLL.Services
{
    public class GenderService : BaseService<Gender>, IGenderService
    {
        private readonly IGenderRepository _genderRepository;

        public GenderService(IGenderRepository genderRepository, IUnitOfWork unitOfWork) 
            : base(genderRepository, unitOfWork)
        {
            _genderRepository = genderRepository;
        }

        protected override Expression<Func<Gender, bool>> GetIdFilterExpression(int id)
            => gender => gender.Id == id;

        public async Task<IEnumerable<GenderDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var genders = await GetAllEntitiesAsync();
            return genders.Select(MapToDto);
        }

        public async Task<GenderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var gender = await GetEntityByIdAsync(id);
            return gender == null ? null : MapToDto(gender);
        }

        public async Task<GenderDto?> CreateAsync(CreateGenderDto createGenderDto, CancellationToken cancellationToken = default)
        {
            var gender = new Gender
            {
                Name = createGenderDto.Name,
                IsActive = createGenderDto.IsActive
            };

            var created = await CreateEntityAsync(gender, cancellationToken);
            if (!created) return null;

            return MapToDto(gender);
        }

        public async Task<bool> UpdateAsync(int id, UpdateGenderDto updateGenderDto, CancellationToken cancellationToken = default)
        {
            var gender = await GetEntityByIdAsync(id);
            if (gender == null) return false;

            if (!string.IsNullOrEmpty(updateGenderDto.Name)) gender.Name = updateGenderDto.Name;
            if (updateGenderDto.IsActive.HasValue) gender.IsActive = updateGenderDto.IsActive.Value;

            return await UpdateEntityAsync(gender, cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var gender = await GetEntityByIdAsync(id);
            if (gender == null) return false;
            return await DeleteEntityAsync(gender, cancellationToken);
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            return await TogglePropertyAsync(id, gender => gender.IsActive = !gender.IsActive, cancellationToken);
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

