using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1EFCore
{
    public class Instructor
    {
        [Key]
        public int StudId { get; set; }

        [Required]
        [MaxLength(70)]
        public string? FullName { get; set; }
    }
}
