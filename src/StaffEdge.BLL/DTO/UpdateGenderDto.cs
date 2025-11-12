using System.ComponentModel.DataAnnotations;

namespace StaffEdge.BLL.DTO
{
    public class UpdateGenderDto
    {
        [MaxLength(50)]
        public string? Name { get; set; }
        public bool? IsActive { get; set; }
    }
}

