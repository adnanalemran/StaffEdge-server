using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class CreateGenderDto
    {
        // Make gender name optional by removing Required/MinLength constraints.
        // MaxLength is kept to prevent excessively long values if provided.
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        public string? Name { get; set; }

        public bool IsActive { get; set; } = true;
    }
}


