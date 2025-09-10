using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.Airline_Models
{
    [PrimaryKey(nameof(Emp_Id))]
    internal class Emp_Qualifications
    {
        public int Emp_Id { get; set; }
        public string? Qualifications { get; set; }

    }
}
