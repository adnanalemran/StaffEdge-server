using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.DAL.Domain
{
    public class Holiday
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
