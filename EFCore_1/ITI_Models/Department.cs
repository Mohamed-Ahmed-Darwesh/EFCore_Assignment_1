using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.ITI_Models
{
    internal class Department
    {
        public int Id { get; set; }
        [Length(10,100)]
        public string? Name { get; set; }
        public DateTime Hiring_Date { get; set; }
        public int Ins_Id { get; set; }
    }
}
