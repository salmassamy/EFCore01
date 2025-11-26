using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1EFCore
{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }

        [Required]
        [MaxLength(50)]
        public string? DeptName { get; set; }
    }
}
