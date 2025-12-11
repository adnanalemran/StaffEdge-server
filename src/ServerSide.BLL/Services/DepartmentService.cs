using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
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

        protected override Expression<Func<Department, bool>> GetIdFilterExpression(int id)
            => department => department.Id == id;

        public async Task<DepartmentDto?> CreateAsync(CreateDepartmentDto createDepartmentDto, CancellationToken cancellationToken = default)
        {
            try
            {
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

                await _departmentRepository.AddAsync(department, cancellationToken);
                var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);

                if (!saved) return null;

                return MapToDto(department, manager);
            }
            catch (DbUpdateException ex)
            {
                // Handle database constraint violations
                throw new InvalidOperationException($"Failed to create department: {ex.InnerException?.Message ?? ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An error occurred while creating department: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var department = await GetEntityByIdAsync(id);
                if (department == null) return false;
                
                await _departmentRepository.RemoveAsync(department, cancellationToken);
                return await UnitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                // Handle database constraint violations (e.g., department has employees)
                throw new InvalidOperationException($"Failed to delete department: {ex.InnerException?.Message ?? ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An error occurred while deleting department: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var departments = await GetAllEntitiesAsync(
                include: query => query.Include(d => d.Manager)
            );

            return departments.Select(d => MapToDto(d, d.Manager)).ToList();
        }

        public async Task<DepartmentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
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

