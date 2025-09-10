using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_1.DB_Contexts
{
    internal class AirlinDBContext : DbContext
    {
        public AirlinDBContext() : base()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .; Database = Airline_DB ; Trusted_Connection = true ; TrustServerCertificate = true ");
        }
        DbSet<Airline_Models.Aircraft> Aircrafts { get; set; }
        DbSet<Airline_Models.Employee> Employees { get; set; }
        DbSet<Airline_Models.Route> Routes { get; set; }
        DbSet<Airline_Models.Airline> Airlines { get; set; }
        DbSet<Airline_Models.Transaction> Transactions { get; set; }
        DbSet<Airline_Models.Emp_Qualifications> Emp_Qualifications { get; set; }
        DbSet<Airline_Models.Aircraft_Routes> Aircraft_Routes { get; set; }
        DbSet<Airline_Models.Airline_Phones> Airline_Phones { get; set; }

        }
}
