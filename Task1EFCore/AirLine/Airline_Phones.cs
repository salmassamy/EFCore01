using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1EFCore.AirLine
{
    internal class Airline_Phones
    {
        [Key]
        public int AL_Id { get; set; }

        [Required]
        public string? Phones { get; set; }
    }
}
