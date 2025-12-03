using StaffEdge.DAL.Domain;
using StaffEdge.DAL.Interface;
using StaffEdge.DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.BLL.Services
{
    public class WorkdayService : IWorkdayRepository
    {
        private readonly IWorkdayRepository _workdayRepository;
        private readonly IUnitOfWork _unitOfWork;



        public WorkdayService(IWorkdayRepository workdayRepository, IUnitOfWork unitOfWork)
        {
            _workdayRepository = workdayRepository;
            _unitOfWork = unitOfWork;
        }

        public Task CreateAsync(WorkDay gender, CancellationToken cancellationToken = default)
        {
            var workday = new WorkDay
            {
                Name = creare
            }
        }

        public async Task<Boolean> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
           await _workdayRepository.DeleteAsync(id, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public Task<IEnumerable<WorkDay>> GetAllAsync(CancellationToken cancellationToken = default)
        {
           var workdays =  _workdayRepository.GetAllAsync(cancellationToken);
            return workdays;
        }

        public Task<WorkDay?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var workday = _workdayRepository.GetByIdAsync(id, cancellationToken);
            return workday;
        }

        public Task UpdateAsync(WorkDay gender, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        Task IWorkdayRepository.DeleteAsync(int id, CancellationToken cancellationToken)
        {
            return DeleteAsync(id, cancellationToken);
        }
    }
}
