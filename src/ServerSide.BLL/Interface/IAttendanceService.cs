using ServerSide.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface IAttendanceService
    {
        Task<AttendanceDto?> ClockInAsync(int employeeId, ClockInDto clockInDto, CancellationToken cancellationToken = default);
        Task<AttendanceDto?> ClockOutAsync(int employeeId, ClockOutDto clockOutDto, CancellationToken cancellationToken = default);
        Task<AttendanceDto?> GetTodayAttendanceAsync(int employeeId, CancellationToken cancellationToken = default);
        Task<List<AttendanceDto>> GetByEmployeeAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);
        Task<List<AttendanceDto>> GetAllAsync(DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);
        Task<AttendanceDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
