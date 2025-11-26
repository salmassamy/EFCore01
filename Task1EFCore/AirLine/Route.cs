using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1EFCore.AirLine
{
    internal class Route
    {
        [Key]
        public int Id { get; set; }
        public int Distance { get; set; }
        public string? Destination { get; set; }
        public string? Origin { get; set; }
        public string? Classification { get; set; }
    }
}
