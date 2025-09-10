using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.Airline_Models
{
    internal class Transaction
    {
        public int Id { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        [Range(0.01, double.MaxValue)]
        public double Amount { get; set; }

        public DateTime Date { get; set; }
        [Required]
        public double AL_Id { get; set; }
    }
}
