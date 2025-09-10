using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.Airline_Models
{
    [PrimaryKey(nameof(AL_Id), nameof(Phone))]
    internal class Airline_Phones
    {
        public int AL_Id { get; set; }
        [Phone]
        public string? Phone { get; set; }
    }
}
