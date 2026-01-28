using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class CreateWorkDayDto
    {
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        public string? Name { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
