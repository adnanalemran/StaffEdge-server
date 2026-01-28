using ServerSide.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface IWorkSheetService
    {
        Task<WorkSheetDto> CreateAsync(CreateWorkSheetDto dto, int createdBy, CancellationToken cancellationToken = default);
        Task<WorkSheetDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<WorkSheetDto>> GetByEmployeeAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);
        Task<List<WorkSheetDto>> GetAllAsync(DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);
        Task<WorkSheetDto> UpdateAsync(int id, UpdateWorkSheetDto dto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ImportResultDto> ImportFromFileAsync(byte[] fileContent, string fileName, int createdBy, CancellationToken cancellationToken = default);
        Task<ImportResultDto> BulkCreateAsync(List<CreateWorkSheetDto> records, int createdBy, CancellationToken cancellationToken = default);
        Task<byte[]> ExportToCsvAsync(DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);
    }
}
