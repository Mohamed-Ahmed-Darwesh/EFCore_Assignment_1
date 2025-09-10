using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.Airline_Models
{

    internal class Employee
    {
        public int Id { get; set; }

        [Required]
        [StringLength(80, MinimumLength = 2)]
        public string? Name { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        public string? Gender { get; set; }

        [StringLength(60)]
        public string? Position { get; set; }

        [Range(1950, 2010)]
        public int BD_Year { get; set; }

        [Range(1, 12)]
        public int BD_Month { get; set; }

        [Range(1, 31)]
        public int BD_Day { get; set; }


        [Required]
        public int AL_Id { get; set; }
        [NotMapped] 
        public int Age 
        { 
            get 
            {
                var today = DateTime.Today;
                var birthDate = new DateTime(BD_Year, BD_Month, BD_Day);
                var age = today.Year - birthDate.Year;
                if (birthDate > today.AddYears(-age)) age--;
                return age;
            }
        }
    }
}
