using Microsoft.EntityFrameworkCore;


namespace EFCore_1
{
    internal class ITI_DB_Context : DbContext
    {
        public ITI_DB_Context():base()
        {
            
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .; Database = ITI_DB ; Trusted_Connection = true ; TrustServerCertificate = true ");
        }

        DbSet<ITI_Models.Instructor> Instructors { get; set; }
        DbSet<ITI_Models.Department> Departments { get; set; }
        DbSet<ITI_Models.Course> Courses { get; set; }
        DbSet<ITI_Models.Topic> Topics { get; set; }
        DbSet<ITI_Models.Student> Students { get; set; }
        DbSet<ITI_Models.Course_Ins> Course_Ins { get; set; }
        DbSet<ITI_Models.Stud_Course> Stud_Courses { get; set; }



        }
}
