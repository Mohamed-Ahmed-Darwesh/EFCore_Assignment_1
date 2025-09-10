using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.ITI_Models
{
    internal class Course
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Duration { get; set; }
        [StringLength(50,MinimumLength =5)]
        public string? Description { get; set; }
        public int Top_Id { get; set; }
    }
}
