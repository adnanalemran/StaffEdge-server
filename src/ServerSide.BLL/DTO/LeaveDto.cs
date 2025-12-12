using System;
using System.Collections.Generic;
using System.Text;

namespace ServerSide.BLL.DTO
{
    public class LeaveDto
    {
       
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public int EmployeeId { get; set; }

            public bool IsActive { get; set; }
            public EmployeeDto? Employee { get; set; }
            public DateTime CreatedAt { get; set; }
      
    }
    public class EmployeeDto
        {
            public int Id { get; set; }
            public string? Name { get; set; }
        }
}
