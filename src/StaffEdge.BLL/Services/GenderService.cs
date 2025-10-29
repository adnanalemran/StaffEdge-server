using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using StaffEdge.DAL.Domain;
using StaffEdge.DAL.Interface;

namespace StaffEdge.BLL.Services
{
    public class GenderService
    {
        private readonly IGenderRepository _genderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GenderService(IGenderRepository genderRepository, IUnitOfWork unitOfWork)
        {
            _genderRepository = genderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Gender>> GetAllAsync(CancellationToken cancellationToken = default)
            => await _genderRepository.GetAllAsync(cancellationToken);

        public async Task<Gender?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => await _genderRepository.GetByIdAsync(id, cancellationToken);

        public async Task<bool> CreateAsync(Gender gender, CancellationToken cancellationToken = default)
        {
            await _genderRepository.AddAsync(gender, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> UpdateAsync(Gender gender, CancellationToken cancellationToken = default)
        {
            await _genderRepository.UpdateAsync(gender, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _genderRepository.DeleteAsync(id, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}


