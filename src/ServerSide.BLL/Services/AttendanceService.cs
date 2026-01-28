using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AttendanceService(IAttendanceRepository attendanceRepository, IUnitOfWork unitOfWork)
        {
            _attendanceRepository = attendanceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<AttendanceDto?> ClockInAsync(int employeeId, ClockInDto clockInDto, CancellationToken cancellationToken = default)
        {
            // Check if employee already clocked in today
            var todayAttendance = await _attendanceRepository.GetTodayAttendanceAsync(employeeId, cancellationToken);
            if (todayAttendance != null && todayAttendance.ClockOutTime == null)
            {
                return null; // Already clocked in
            }

            var clockInUtc = clockInDto.ClientClockInTime.HasValue
                ? clockInDto.ClientClockInTime.Value.ToUniversalTime()
                : DateTime.UtcNow;

            var attendance = new Attendance
            {
                EmployeeId = employeeId,
                ClockInTime = clockInUtc,
                WorkLocation = clockInDto.WorkLocation ?? "office",
                Notes = clockInDto.Notes,
                Status = AttendanceStatus.Present,
                CreatedAt = clockInUtc
            };

            await _attendanceRepository.Create(attendance);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapToDto(attendance);
        }

        public async Task<AttendanceDto?> ClockOutAsync(int employeeId, ClockOutDto clockOutDto, CancellationToken cancellationToken = default)
        {
            var todayAttendance = await _attendanceRepository.GetTodayAttendanceAsync(employeeId, cancellationToken);
            if (todayAttendance == null || todayAttendance.ClockOutTime != null)
            {
                return null; // No active clock-in found
            }

            var clockOutTime = DateTime.UtcNow;
            todayAttendance.ClockOutTime = clockOutTime;
            todayAttendance.BreakDuration = clockOutDto.BreakDuration;
            todayAttendance.Notes = string.IsNullOrWhiteSpace(todayAttendance.Notes) 
                ? clockOutDto.Notes 
                : $"{todayAttendance.Notes}\n{clockOutDto.Notes}";
            todayAttendance.UpdatedAt = DateTime.UtcNow;

            // Calculate total work hours
            var totalTime = clockOutTime - todayAttendance.ClockInTime;
            if (clockOutDto.BreakDuration.HasValue)
            {
                totalTime = totalTime.Subtract(clockOutDto.BreakDuration.Value);
            }
            todayAttendance.TotalWorkHours = totalTime;

            await _attendanceRepository.Update(todayAttendance, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapToDto(todayAttendance);
        }

        public async Task<AttendanceDto?> GetTodayAttendanceAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            var attendance = await _attendanceRepository.GetTodayAttendanceAsync(employeeId, cancellationToken);
            return attendance == null ? null : MapToDto(attendance);
        }

        public async Task<List<AttendanceDto>> GetByEmployeeAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
        {
            var attendances = await _attendanceRepository.GetByEmployeeAsync(employeeId, startDate, endDate, cancellationToken);
            return attendances.Select(MapToDto).ToList();
        }

        public async Task<List<AttendanceDto>> GetAllAsync(DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
        {
            List<Attendance> attendances;
            
            if (startDate.HasValue || endDate.HasValue)
            {
                var start = startDate ?? DateTime.UtcNow.AddDays(-30);
                var end = endDate ?? DateTime.UtcNow;
                attendances = await _attendanceRepository.GetByDateRangeAsync(start, end, cancellationToken);
            }
            else
            {
                attendances = await _attendanceRepository.GetAll(null, null);
            }

            return attendances.Select(MapToDto).ToList();
        }

        public async Task<AttendanceDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var attendances = await _attendanceRepository.GetAll(a => a.Id == id, null);
            var attendance = attendances.FirstOrDefault();
            if (attendance == null) return null;
            
            // Load employee if not loaded
            if (attendance.Employee == null)
            {
                // Re-fetch with include
                var attendanceWithEmployee = await _attendanceRepository.GetByEmployeeAsync(attendance.EmployeeId, null, null, cancellationToken);
                attendance = attendanceWithEmployee.FirstOrDefault(a => a.Id == id);
            }
            
            return attendance == null ? null : MapToDto(attendance);
        }

        private static AttendanceDto MapToDto(Attendance attendance)
        {
            return new AttendanceDto
            {
                Id = attendance.Id,
                EmployeeId = attendance.EmployeeId,
                EmployeeName = attendance.Employee?.Name,
                ClockInTime = attendance.ClockInTime,
                ClockOutTime = attendance.ClockOutTime,
                BreakDuration = attendance.BreakDuration,
                TotalWorkHours = attendance.TotalWorkHours,
                WorkLocation = attendance.WorkLocation,
                Notes = attendance.Notes,
                Status = (int)attendance.Status,
                StatusName = attendance.Status.ToString(),
                CreatedAt = attendance.CreatedAt,
                UpdatedAt = attendance.UpdatedAt
            };
        }
    }
}
