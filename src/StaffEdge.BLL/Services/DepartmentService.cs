using StaffEdge.BLL.DTO;
using StaffEdge.BLL.Interface;
using StaffEdge.DAL.Domain;
using StaffEdge.DAL.Interface;
using StaffEdge.DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.BLL.Services
{
    public class DepartmentService : IDepartmentService
    
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDepartmentRepository _departmentRepository;
        public DepartmentService(IDepartmentRepository departmentRepository, IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _departmentRepository = departmentRepository;
        }

        public async Task<bool> CreateAsync(DepartmentDto departmentDto, CancellationToken cancellationToken = default)
        {
            try
            {
                var data = new Department
                {
                    Name = departmentDto.Name,
                    Description = departmentDto.Description,
                    ManagerId = departmentDto.ManagerId,

                    IsActive = departmentDto.IsActive
                };

                await _departmentRepository.Create(data);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var department = await _departmentRepository.Get(d => d.Id == id);
            if (department == null) return false;
            await _departmentRepository.Remove(department);
            return true;

        }

        public async Task<IEnumerable<DepartmentDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var departments = await _departmentRepository.GetAll();
            var departmentDtos = departments.Select(d => new DepartmentDto
            {
                Name = d.Name,
                Description = d.Description,
                IsActive = d.IsActive,
                ManagerId = d.ManagerId
            });
            return departmentDtos;
        }

        public async Task<DepartmentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var dept = await _departmentRepository.Get(d => d.Id == id);
            if (dept == null) return null;
            return new DepartmentDto
            {
                Name = dept.Name,
                Description = dept.Description,
                IsActive = dept.IsActive,
                ManagerId = dept.ManagerId
            };
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            var department = await _departmentRepository.Get(d => d.Id == id);
            if (department == null) return false;
            department.IsActive = !department.IsActive;
            await _departmentRepository.UpdateAsync(department);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> UpdateAsync(int id, DepartmentDto departmentDto, CancellationToken cancellationToken = default)
        {
            var department = await _departmentRepository.Get(d => d.Id == id);
            if (department == null) return false;

            if (!string.IsNullOrEmpty(departmentDto.Name)) department.Name = departmentDto.Name;
            if (departmentDto.Description != null) department.Description = departmentDto.Description;
            // ManagerId and IsActive are value types; allow updates
            department.ManagerId = departmentDto.ManagerId;
            department.IsActive = departmentDto.IsActive;

            await _departmentRepository.UpdateAsync(department);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        
    }
}
