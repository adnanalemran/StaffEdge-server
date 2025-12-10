using StaffEdge.BLL.DTO;
using StaffEdge.BLL.Interface;
using StaffEdge.DAL.Domain;
using StaffEdge.DAL.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StaffEdge.BLL.Services
{
    public class DepartmentService : BaseService<Department>, IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IUserRepository _userRepository;

        public DepartmentService(IDepartmentRepository departmentRepository, IUnitOfWork unitOfWork, IUserRepository userRepository)
            : base(departmentRepository, unitOfWork)
        {
            _departmentRepository = departmentRepository;
            _userRepository = userRepository;
        }

        protected override int GetIdProperty(Department entity) => entity.Id;

        public async Task<DepartmentDto?> CreateAsync(CreateDepartmentDto createDepartmentDto, CancellationToken cancellationToken = default)
        {
            // Validate manager exists
            var manager = await _userRepository.GetByIdAsync(createDepartmentDto.ManagerId, cancellationToken);
            if (manager == null)
                return null;

            var department = new Department
            {
                Name = createDepartmentDto.Name,
                Description = createDepartmentDto.Description ?? string.Empty,
                ManagerId = createDepartmentDto.ManagerId,
                IsActive = createDepartmentDto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _departmentRepository.Create(department);
            var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);

            if (!saved) return null;

            // Return the created department with manager info
            return MapToDto(department, manager);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var department = await GetEntityByIdAsync(id);
            if (department == null) return false;
            
            await _departmentRepository.Remove(department);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            // Use eager loading to get departments with managers in one query
            var departments = await GetAllEntitiesAsync(
                include: query => query.Include(d => d.Manager)
            );

            return departments.Select(d => MapToDto(d, d.Manager)).ToList();
        }

        public async Task<DepartmentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            // Use eager loading to include manager
            var department = await GetEntityByIdAsync(
                id, 
                include: query => query.Include(d => d.Manager)
            );

            if (department == null) return null;

            return MapToDto(department, department.Manager);
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            return await TogglePropertyAsync(id, department => department.IsActive = !department.IsActive, cancellationToken);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDepartmentDto updateDepartmentDto, CancellationToken cancellationToken = default)
        {
            var department = await GetEntityByIdAsync(id);
            if (department == null) return false;

            // Validate manager if being updated
            if (updateDepartmentDto.ManagerId.HasValue)
            {
                var manager = await _userRepository.GetByIdAsync(updateDepartmentDto.ManagerId.Value, cancellationToken);
                if (manager == null) return false;
                department.ManagerId = updateDepartmentDto.ManagerId.Value;
            }

            if (!string.IsNullOrEmpty(updateDepartmentDto.Name))
                department.Name = updateDepartmentDto.Name;

            if (updateDepartmentDto.Description != null)
                department.Description = updateDepartmentDto.Description;

            if (updateDepartmentDto.IsActive.HasValue)
                department.IsActive = updateDepartmentDto.IsActive.Value;

            return await UpdateEntityAsync(department, cancellationToken);
        }

        private static DepartmentDto MapToDto(Department department, User? manager)
        {
            return new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                IsActive = department.IsActive,
                ManagerId = department.ManagerId,
                CreatedAt = department.CreatedAt,
                Manager = manager == null ? null : new ManagerDto 
                { 
                    Id = manager.Id, 
                    Name = manager.Name 
                }
            };
        }
    }
}
