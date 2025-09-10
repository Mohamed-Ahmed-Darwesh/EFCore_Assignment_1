using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.Airline_Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    internal class Route
    {
        public int Id { get; set; }

        [Range(1, 5000, ErrorMessage = "Distance must be greater than zero.")]
        public int Distance { get; set; }

        [StringLength(100)]
        public string? Origin { get; set; }

        [StringLength(100)]
        public string? Destination { get; set; }

        [StringLength(50)]
        public string? Classification { get; set; }
    }
}
