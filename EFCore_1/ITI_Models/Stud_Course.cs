using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.ITI_Models
{
    [PrimaryKey(nameof(Course_Id), nameof(Stud_Id))]
    internal class Stud_Course
    {
        public int Stud_Id { get; set; }
        public int Course_Id { get; set; }
        [Range(0, 100)]
        public string? Grade { get; set; }
    }
}
