using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.ITI_Models
{
    internal class Instructor
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        [Precision(8, 2)]
        public double Bonus { get; set; }
        [Precision(12, 2)]
        public double Salary { get; set; }
        [Precision(8, 2)]
        public double Hour_Rate { get; set; }
        public int Dept_Id { get; set; }
    }
}
