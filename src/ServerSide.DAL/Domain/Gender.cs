using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    public class Gender
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        // active = 1, inactive = 0 (maps to SQL bit 1/0)
        public bool IsActive { get; set; } = true;
    }
}



