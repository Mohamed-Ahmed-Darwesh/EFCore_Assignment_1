using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.Airline_Models
{
    internal class Airline
    {
        public int Id { get; set; }
        [StringLength(120)]
        public string? Name { get; set; }
        public string? Address { get; set; }
        [Display(Name = "Contact Person")]
        public string? Cont_person { get; set; }
    }
}
