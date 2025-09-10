using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.ITI_Models
{
    internal class Student
    {
        public int Id { get; set; }
        [Required]
        public string? FName { get; set; }
        public string? LName { get; set; }
        [MaxLength(100)]
        public string? Address { get; set; }
        [Range(17, 70)]
        public int Age { get; set; }
        public int Dept_Id { get; set; }

    }
}
