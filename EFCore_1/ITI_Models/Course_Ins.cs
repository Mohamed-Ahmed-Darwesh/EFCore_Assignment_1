using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.ITI_Models
{
    [PrimaryKey(nameof(Course_Id), nameof(Ins_Id))]
    internal class Course_Ins
    {
        public int Course_Id { get; set; }
        public int Ins_Id { get; set; }
        public string? Evaluation { get; set; }
    }
}
