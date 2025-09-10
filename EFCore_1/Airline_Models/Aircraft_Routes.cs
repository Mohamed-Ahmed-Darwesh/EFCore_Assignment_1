using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.Airline_Models
{
    [PrimaryKey(nameof(AC_Id) , nameof(Route_Id))]
    internal class Aircraft_Routes
    {
        public int AC_Id { get; set; }
        public int Route_Id { get; set; }
        public DateTime Departure { get; set; }
        [Range(1, 850)]
        public int Num_Of_Pass { get; set; }
        [Precision(10,2)]
        public double Price { get; set; }
        public DateTime Arrival { get; set; }

    }
}
