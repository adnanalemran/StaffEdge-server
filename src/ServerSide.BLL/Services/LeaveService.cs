using Microsoft.EntityFrameworkCore;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using ServerSide.DAL.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    public class LeaveService : BaseService<Leave>, ILeaveService
    {
        private readonly ILeaveRepository _leaveRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserLeaveBalanceRepository _userLeaveBalanceRepository;
        private readonly IEmailService _emailService;
        private readonly AppDbContext _context;

        public LeaveService(
            ILeaveRepository leaveRepository, 
            IUnitOfWork unitOfWork, 
            IUserRepository userRepository,
            IUserLeaveBalanceRepository userLeaveBalanceRepository,
            IEmailService emailService,
            AppDbContext context) 
            : base(leaveRepository, unitOfWork)
        {
            _leaveRepository = leaveRepository;
            _userRepository = userRepository;
            _userLeaveBalanceRepository = userLeaveBalanceRepository;
            _emailService = emailService;
            _context = context;
        }

        protected override Expression<Func<Leave, bool>> GetIdFilterExpression(int id)
            => leave => leave.Id == id;

        public async Task<IEnumerable<LeaveDto>> GetAllAsync(int? userId = null, int? userRole = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Leaves
                .Include(l => l.Employee)
                .Include(l => l.Approver)
                .Include(l => l.LeaveBalance)
                .AsNoTracking();

            // Only Admin (Role = 1) can see all leaves
            // Everyone else (Employee, null, unknown) should only see their own leaves
            if (userRole != (int)Role.Admin)
            {
                // If not admin, filter to show only their own leaves
                if (userId.HasValue)
                {
                    query = query.Where(l => l.EmployeeId == userId.Value);
                }
                else
                {
                    // If userId is not available, return empty list for security
                    return new List<LeaveDto>();
                }
            }
            // If userRole is Admin, show all leaves (no filter)

            var leaves = await query.ToListAsync(cancellationToken);

            return leaves.Select(l => MapToDto(l)).ToList();
        }

        public async Task<LeaveDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var leave = await _context.Leaves
                .Include(l => l.Employee)
                .Include(l => l.Approver)
                .Include(l => l.LeaveBalance)
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

            if (leave == null) return null;

            return MapToDto(leave);
        }

        public async Task<(bool Success, LeaveDto? Leave, string? ErrorMessage)> ApplyLeaveAsync(int userId, ApplyLeaveDto applyLeaveDto, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate dates
                if (applyLeaveDto.EndDate < applyLeaveDto.StartDate)
                {
                    return (false, null, "End date must be after or equal to start date");
                }

                // Calculate number of days (inclusive)
                var numberOfDays = (applyLeaveDto.EndDate.Date - applyLeaveDto.StartDate.Date).Days + 1;
                if (numberOfDays <= 0)
                {
                    return (false, null, "Invalid date range");
                }

                // Get user
                var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
                if (user == null)
                {
                    return (false, null, "User not found");
                }

                // Check leave balance - find LeaveBalance by userId and leaveBalanceId
                var balance = await _context.LeaveBalances
                    .FirstOrDefaultAsync(lb => lb.UserId == userId && lb.Id == applyLeaveDto.LeaveBalanceId, cancellationToken);
                
                if (balance == null)
                {
                    return (false, null, $"No leave balance found for this user. Please contact administrator to allocate leave days.");
                }

                if (balance.AvailableDay < numberOfDays)
                {
                    return (false, null, $"Insufficient leave balance. Available: {balance.AvailableDay} days, Requested: {numberOfDays} days");
                }

                // Create leave application
                var leave = new Leave
                {
                    EmployeeId = userId,
                    LeaveBalanceId = applyLeaveDto.LeaveBalanceId,
                    StartDate = applyLeaveDto.StartDate.Date,
                    EndDate = applyLeaveDto.EndDate.Date,
                    NumberOfDays = numberOfDays,
                    Reason = applyLeaveDto.Reason,
                    Description = applyLeaveDto.Description,
                    Status = LeaveStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                await _leaveRepository.Create(leave);
                var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);

                if (!saved)
                {
                    return (false, null, "Failed to submit leave application");
                }

                // Reload leave with includes
                var createdLeave = await _context.Leaves
                    .Include(l => l.Employee)
                    .Include(l => l.LeaveBalance)
                    .FirstOrDefaultAsync(l => l.Id == leave.Id, cancellationToken);

                // Send email notification to admin
                await SendLeaveApplicationEmailAsync(createdLeave!, cancellationToken);

                return (true, MapToDto(createdLeave!), null);
            }
            catch (Exception ex)
            {
                return (false, null, $"An error occurred: {ex.Message}");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> ApproveLeaveAsync(int leaveId, int approverId, ApproveLeaveDto? approveLeaveDto = null, CancellationToken cancellationToken = default)
        {
            try
            {
                // Load with tracking since we need to update these entities
                var leave = await _context.Leaves
                    .Include(l => l.Employee)
                    .Include(l => l.LeaveBalance)
                    .AsTracking() // Explicitly enable tracking for updates
                    .FirstOrDefaultAsync(l => l.Id == leaveId, cancellationToken);

                if (leave == null)
                {
                    return (false, "Leave application not found");
                }

                if (leave.Status != LeaveStatus.Pending)
                {
                    return (false, $"Leave application is already {leave.Status.ToString()}");
                }

                // Use the already-loaded LeaveBalance from the include, or load it if not loaded
                var balance = leave.LeaveBalance;
                if (balance == null)
                {
                    // If not loaded, query it separately with tracking
                    balance = await _context.LeaveBalances
                        .AsTracking() // Explicitly enable tracking for updates
                        .FirstOrDefaultAsync(lb => lb.UserId == leave.EmployeeId && lb.Id == leave.LeaveBalanceId, cancellationToken);
                    
                    if (balance == null)
                    {
                        return (false, "Leave balance not found");
                    }
                }

                // Verify the balance belongs to the correct user
                if (balance.UserId != leave.EmployeeId || balance.Id != leave.LeaveBalanceId)
                {
                    return (false, "Leave balance mismatch");
                }

                if (balance.AvailableDay < leave.NumberOfDays)
                {
                    return (false, $"Insufficient leave balance. Available: {balance.AvailableDay} days, Requested: {leave.NumberOfDays} days");
                }

                // Update leave status
                leave.Status = LeaveStatus.Approved;
                leave.ApprovedBy = approverId;
                leave.ApprovedAt = DateTime.UtcNow;

                // Update leave balance - increment UsedDays and recalculate AvailableDay
                balance.UsedDays += leave.NumberOfDays;
                balance.AvailableDay = balance.TotalDays - balance.UsedDays;

                var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);
                if (!saved)
                {
                    return (false, "Failed to approve leave");
                }

                // Reload leave with Employee and Approver for email sending
                leave = await _context.Leaves
                    .Include(l => l.Employee)
                    .Include(l => l.Approver)
                    .Include(l => l.LeaveBalance)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(l => l.Id == leaveId, cancellationToken);

                // Send approval email
                if (leave != null && !string.IsNullOrEmpty(leave.Employee?.Email))
                {
                    await SendLeaveApprovalEmailAsync(leave, cancellationToken);
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> RejectLeaveAsync(int leaveId, int approverId, RejectLeaveDto rejectLeaveDto, CancellationToken cancellationToken = default)
        {
            try
            {
                // Load with tracking since we need to update this entity
                var leave = await _context.Leaves
                    .Include(l => l.Employee)
                    .Include(l => l.LeaveBalance)
                    .AsTracking() // Explicitly enable tracking for updates
                    .FirstOrDefaultAsync(l => l.Id == leaveId, cancellationToken);

                if (leave == null)
                {
                    return (false, "Leave application not found");
                }

                if (leave.Status != LeaveStatus.Pending)
                {
                    return (false, $"Leave application is already {leave.Status.ToString()}");
                }

                // Update leave status
                leave.Status = LeaveStatus.Rejected;
                leave.ApprovedBy = approverId;
                leave.ApprovedAt = DateTime.UtcNow;
                leave.RejectionReason = rejectLeaveDto.RejectionReason;

                var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);
                if (!saved)
                {
                    return (false, "Failed to reject leave");
                }

                // Reload leave with Employee and Approver for email sending
                leave = await _context.Leaves
                    .Include(l => l.Employee)
                    .Include(l => l.Approver)
                    .Include(l => l.LeaveBalance)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(l => l.Id == leaveId, cancellationToken);

                // Send rejection email
                if (leave != null && !string.IsNullOrEmpty(leave.Employee?.Email))
                {
                    await SendLeaveRejectionEmailAsync(leave, cancellationToken);
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> CancelLeaveAsync(int leaveId, int userId, CancellationToken cancellationToken = default)
        {
            try
            {
                // Load with tracking since we need to delete this entity
                var leave = await _context.Leaves
                    .Include(l => l.LeaveBalance)
                    .AsTracking() // Explicitly enable tracking for deletion
                    .FirstOrDefaultAsync(l => l.Id == leaveId, cancellationToken);

                if (leave == null)
                {
                    return (false, "Leave application not found");
                }

                // Only allow canceling own leaves
                if (leave.EmployeeId != userId)
                {
                    return (false, "You can only cancel your own leave requests");
                }

                // Only allow canceling pending leaves
                if (leave.Status != LeaveStatus.Pending)
                {
                    return (false, $"Cannot cancel leave. Leave is already {leave.Status.ToString()}");
                }

                // Delete the leave request
                _context.Leaves.Remove(leave);
                var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);

                if (!saved)
                {
                    return (false, "Failed to cancel leave request");
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}");
            }
        }

        public async Task<IEnumerable<UserLeaveBalanceDto>> GetUserLeaveBalancesAsync(int userId, CancellationToken cancellationToken = default)
        {
            // Get user first to ensure we have the name
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            var userName = user?.Name;
            
            // Find LeaveBalance records by userId - filter is applied at database level
            var leaveBalances = await _context.LeaveBalances
                .Include(lb => lb.User)
                .Where(lb => lb.UserId == userId)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            
            // Map to UserLeaveBalanceDto - use user name from separate query or from included User
            return leaveBalances.Select(lb => new UserLeaveBalanceDto
            {
                Id = lb.Id,
                UserId = lb.UserId,
                UserName = userName ?? lb.User?.Name,
                LeaveBalanceId = lb.Id,
                LeaveBalanceName = lb.Name,
                TotalDays = lb.TotalDays,
                UsedDays = lb.UsedDays,
                AvailableDays = lb.AvailableDay,
                CreatedAt = lb.CreatedAt,
                UpdatedAt = null
            }).ToList();
        }

        public async Task<UserLeaveBalanceResponseDto> GetUserLeaveBalancesWithTypesAsync(int userId, CancellationToken cancellationToken = default)
        {
            // Get user for name
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            
            // Get only the user's allocated leave balances
            var balances = await _userLeaveBalanceRepository.GetByUserIdAsync(userId, cancellationToken);
            
            // Get all leave balances with user info
            var leaveBalanceIds = balances.Select(b => b.LeaveBalanceId).Distinct().ToList();
            var leaveBalances = await _context.LeaveBalances
                .Include(lb => lb.User)
                .Where(lb => leaveBalanceIds.Contains(lb.Id))
                .ToListAsync(cancellationToken);
            
            var leaveBalanceDict = leaveBalances.ToDictionary(lb => lb.Id, lb => lb);
            
            // Map to response DTO with full leave balance data
            var balanceDtos = balances.Select(b => 
            {
                var leaveBalance = leaveBalanceDict.GetValueOrDefault(b.LeaveBalanceId);
                var leaveBalanceDto = leaveBalance != null ? new LeaveBalanceDto
                {
                    Id = leaveBalance.Id,
                    UserId = leaveBalance.UserId,
                    UserName = leaveBalance.User?.Name,
                    Name = leaveBalance.Name,
                    Description = leaveBalance.Description,
                    TotalDays = leaveBalance.TotalDays,
                    UsedDays = leaveBalance.UsedDays,
                    AvailableDay = leaveBalance.AvailableDay,
                    CreatedAt = leaveBalance.CreatedAt
                } : null;

                return new UserLeaveBalanceWithTypeDto
                {
                    Id = b.Id,
                    UserId = b.UserId,
                    UserName = b.User?.Name,
                    LeaveBalanceId = b.LeaveBalanceId,
                    TotalDays = b.TotalDays,
                    UsedDays = b.UsedDays,
                    AvailableDays = b.AvailableDays,
                    CreatedAt = b.CreatedAt,
                    UpdatedAt = b.UpdatedAt,
                    LeaveBalance = leaveBalanceDto ?? new LeaveBalanceDto()
                };
            }).ToList();
            
            return new UserLeaveBalanceResponseDto
            {
                UserId = userId,
                UserName = user?.Name,
                Balances = balanceDtos
            };
        }

        public async Task<(bool Success, UserLeaveBalanceDto? Balance, string? ErrorMessage)> AllocateLeaveBalanceAsync(AllocateLeaveBalanceDto allocateDto, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate user exists
                var user = await _userRepository.GetByIdAsync(allocateDto.UserId, cancellationToken);
                if (user == null)
                {
                    return (false, null, "User not found");
                }

                // Validate leave balance exists
                var leaveBalance = await _context.LeaveBalances
                    .FirstOrDefaultAsync(lb => lb.Id == allocateDto.LeaveBalanceId, cancellationToken);
                if (leaveBalance == null)
                {
                    return (false, null, "Leave balance not found");
                }

                // Check if balance already exists
                var existingBalance = await _userLeaveBalanceRepository.GetByUserAndLeaveBalanceAsync(
                    allocateDto.UserId, 
                    allocateDto.LeaveBalanceId, 
                    cancellationToken);

                UserLeaveBalance balance;
                
                if (existingBalance != null)
                {
                    // Update existing balance - add to total days
                    existingBalance.TotalDays = allocateDto.TotalDays;
                    existingBalance.UpdatedAt = DateTime.UtcNow;
                    balance = existingBalance;
                }
                else
                {
                    // Create new balance
                    balance = new UserLeaveBalance
                    {
                        UserId = allocateDto.UserId,
                        LeaveBalanceId = allocateDto.LeaveBalanceId,
                        TotalDays = allocateDto.TotalDays,
                        UsedDays = 0,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _userLeaveBalanceRepository.Create(balance);
                }

                var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);
                if (!saved)
                {
                    return (false, null, "Failed to save leave balance");
                }

                // Reload with includes
                var savedBalance = await _userLeaveBalanceRepository.GetByUserAndLeaveBalanceAsync(
                    allocateDto.UserId,
                    allocateDto.LeaveBalanceId,
                    cancellationToken);

                if (savedBalance == null)
                {
                    return (false, null, "Failed to retrieve saved balance");
                }

                var balanceDto = new UserLeaveBalanceDto
                {
                    Id = savedBalance.Id,
                    UserId = savedBalance.UserId,
                    UserName = savedBalance.User?.Name,
                    LeaveBalanceId = savedBalance.LeaveBalanceId,
                    LeaveBalanceName = leaveBalance.Name,
                    TotalDays = savedBalance.TotalDays,
                    UsedDays = savedBalance.UsedDays,
                    AvailableDays = savedBalance.AvailableDays,
                    CreatedAt = savedBalance.CreatedAt,
                    UpdatedAt = savedBalance.UpdatedAt
                };

                return (true, balanceDto, null);
            }
            catch (Exception ex)
            {
                return (false, null, $"An error occurred: {ex.Message}");
            }
        }

        public async Task<LeaveDto?> CreateAsync(LeaveDto createLeaveDto, CancellationToken cancellationToken = default)
        {
            // This method is kept for backward compatibility but may not be used with new structure
            return null;
        }

        public async Task<bool> UpdateAsync(int id, LeaveDto updateLeaveDto, CancellationToken cancellationToken = default)
        {
            // This method is kept for backward compatibility
            return false;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var leave = await _context.Leaves
                .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
            
            if (leave == null) return false;

            // Only allow deletion of pending leaves
            if (leave.Status != LeaveStatus.Pending)
            {
                return false;
            }

            _context.Leaves.Remove(leave);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

        private static LeaveDto MapToDto(Leave leave)
        {
            return new LeaveDto
            {
                Id = leave.Id,
                EmployeeId = leave.EmployeeId,
                EmployeeName = leave.Employee?.Name,
                EmployeeEmail = leave.Employee?.Email,
                LeaveBalanceId = leave.LeaveBalanceId,
                LeaveBalanceName = leave.LeaveBalance?.Name,
                StartDate = leave.StartDate,
                EndDate = leave.EndDate,
                NumberOfDays = leave.NumberOfDays,
                Reason = leave.Reason,
                Description = leave.Description,
                Status = leave.Status,
                RejectionReason = leave.RejectionReason,
                ApprovedBy = leave.ApprovedBy,
                ApproverName = leave.Approver?.Name,
                ApprovedAt = leave.ApprovedAt,
                CreatedAt = leave.CreatedAt
            };
        }

        private async Task SendLeaveApplicationEmailAsync(Leave leave, CancellationToken cancellationToken)
        {
            try
            {
                var emailBody = BuildLeaveApplicationEmailBody(leave);
                await _emailService.SendEmailAsync(
                    leave.Employee!.Email,
                    "Leave Application Submitted - StaffEdge",
                    emailBody,
                    isHtml: true,
                    cancellationToken);
            }
            catch
            {
                // Log error but don't fail the operation
            }
        }

        private async Task SendLeaveApprovalEmailAsync(Leave leave, CancellationToken cancellationToken)
        {
            try
            {
                if (leave.Employee == null || string.IsNullOrEmpty(leave.Employee.Email))
                {
                    // Employee email not available, skip sending
                    return;
                }

                var emailBody = BuildLeaveApprovalEmailBody(leave);
                var emailSent = await _emailService.SendEmailAsync(
                    leave.Employee.Email,
                    "Leave Application Approved - StaffEdge",
                    emailBody,
                    isHtml: true,
                    cancellationToken);

                if (!emailSent)
                {
                    // Email sending failed, but don't fail the operation
                    // In production, you might want to log this to a logging service
                }
            }
            catch (Exception ex)
            {
                // Log error but don't fail the operation
                // In production, log to a logging service: ex.Message
            }
        }

        private async Task SendLeaveRejectionEmailAsync(Leave leave, CancellationToken cancellationToken)
        {
            try
            {
                if (leave.Employee == null || string.IsNullOrEmpty(leave.Employee.Email))
                {
                    // Employee email not available, skip sending
                    return;
                }

                var emailBody = BuildLeaveRejectionEmailBody(leave);
                var emailSent = await _emailService.SendEmailAsync(
                    leave.Employee.Email,
                    "Leave Application Rejected - StaffEdge",
                    emailBody,
                    isHtml: true,
                    cancellationToken);

                if (!emailSent)
                {
                    // Email sending failed, but don't fail the operation
                    // In production, you might want to log this to a logging service
                }
            }
            catch (Exception ex)
            {
                // Log error but don't fail the operation
                // In production, log to a logging service: ex.Message
            }
        }

        private static string BuildLeaveApplicationEmailBody(Leave leave)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #4CAF50; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 20px; border: 1px solid #ddd; }}
        .info-box {{ background-color: #fff; padding: 15px; margin: 15px 0; border-left: 4px solid #4CAF50; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Leave Application Submitted</h1>
        </div>
        <div class=""content"">
            <p>Hello {leave.Employee?.Name ?? "Employee"},</p>
            <p>Your leave application has been submitted successfully and is pending approval.</p>
            
            <div class=""info-box"">
                <p><strong>Leave Details:</strong></p>
                <p><strong>Start Date:</strong> {leave.StartDate:MMM dd, yyyy}</p>
                <p><strong>End Date:</strong> {leave.EndDate:MMM dd, yyyy}</p>
                <p><strong>Number of Days:</strong> {leave.NumberOfDays}</p>
                <p><strong>Reason:</strong> {leave.Reason}</p>
                {(!string.IsNullOrEmpty(leave.Description) ? $"<p><strong>Description:</strong> {leave.Description}</p>" : "")}
                <p><strong>Status:</strong> <span style=""color: #ff9800;"">Pending Approval</span></p>
            </div>

            <p>You will be notified via email once your leave application has been reviewed.</p>
        </div>
        <div class=""footer"">
            <p>This is an automated message. Please do not reply to this email.</p>
            <p>&copy; {DateTime.UtcNow.Year} StaffEdge. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        private static string BuildLeaveApprovalEmailBody(Leave leave)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #4CAF50; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 20px; border: 1px solid #ddd; }}
        .info-box {{ background-color: #fff; padding: 15px; margin: 15px 0; border-left: 4px solid #4CAF50; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>✓ Leave Application Approved</h1>
        </div>
        <div class=""content"">
            <p>Hello {leave.Employee?.Name ?? "Employee"},</p>
            <p>Your leave application has been <strong style=""color: #4CAF50;"">approved</strong>.</p>
            
            <div class=""info-box"">
                <p><strong>Leave Details:</strong></p>
                <p><strong>Start Date:</strong> {leave.StartDate:MMM dd, yyyy}</p>
                <p><strong>End Date:</strong> {leave.EndDate:MMM dd, yyyy}</p>
                <p><strong>Number of Days:</strong> {leave.NumberOfDays}</p>
                <p><strong>Reason:</strong> {leave.Reason}</p>
                <p><strong>Approved By:</strong> {leave.Approver?.Name ?? "Administrator"}</p>
                <p><strong>Approved At:</strong> {leave.ApprovedAt:MMM dd, yyyy 'at' HH:mm}</p>
            </div>

            <p>Please plan accordingly and ensure your work is covered during your absence.</p>
        </div>
        <div class=""footer"">
            <p>This is an automated message. Please do not reply to this email.</p>
            <p>&copy; {DateTime.UtcNow.Year} StaffEdge. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        private static string BuildLeaveRejectionEmailBody(Leave leave)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #f44336; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 20px; border: 1px solid #ddd; }}
        .info-box {{ background-color: #fff; padding: 15px; margin: 15px 0; border-left: 4px solid #f44336; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Leave Application Rejected</h1>
        </div>
        <div class=""content"">
            <p>Hello {leave.Employee?.Name ?? "Employee"},</p>
            <p>We regret to inform you that your leave application has been <strong style=""color: #f44336;"">rejected</strong>.</p>
            
            <div class=""info-box"">
                <p><strong>Leave Details:</strong></p>
                <p><strong>Start Date:</strong> {leave.StartDate:MMM dd, yyyy}</p>
                <p><strong>End Date:</strong> {leave.EndDate:MMM dd, yyyy}</p>
                <p><strong>Number of Days:</strong> {leave.NumberOfDays}</p>
                <p><strong>Reason:</strong> {leave.Reason}</p>
                <p><strong>Rejection Reason:</strong> {leave.RejectionReason}</p>
                <p><strong>Rejected By:</strong> {leave.Approver?.Name ?? "Administrator"}</p>
                <p><strong>Rejected At:</strong> {leave.ApprovedAt:MMM dd, yyyy 'at' HH:mm}</p>
            </div>

            <p>If you have any questions or concerns, please contact your supervisor or HR department.</p>
        </div>
        <div class=""footer"">
            <p>This is an automated message. Please do not reply to this email.</p>
            <p>&copy; {DateTime.UtcNow.Year} StaffEdge. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}
