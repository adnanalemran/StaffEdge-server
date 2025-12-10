using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class HolidayDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Holiday name is required")]
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date is required")]
        public DateTime Date { get; set; }

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}


