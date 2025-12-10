using System;
using ServerSide.DAL.Domain;

namespace ServerSide.BLL.DTO
{
    public class ManagerDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int ManagerId { get; set; }
        public ManagerDto? Manager { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

