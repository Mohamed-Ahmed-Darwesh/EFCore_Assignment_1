using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.Airline_Models
{

    internal class Aircraft
    {
        public int Id { get; set; }

        [Range(1, 1000, ErrorMessage = "Capacity must be between 1 and 1000.")]
        public int Capacity { get; set; }

        [Required]
        [StringLength(80)]
        public string? Model { get; set; }

        [Display(Name = "Maj Pilot")]
        [StringLength(60)]
        public string? Maj_pilot { get; set; }

        [StringLength(60)]
        public string? Assistant { get; set; }

        [StringLength(50)]
        public string? Host1 { get; set; }

        [StringLength(50)]
        public string? Host2 { get; set; }

        [Display(Name = "Airline Id")]
        public int AL_Id { get; set; }
    }
}
