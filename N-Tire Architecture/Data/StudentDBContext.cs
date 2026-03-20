using Microsoft.EntityFrameworkCore;
using N_Tire_Architecture.Models;

namespace N_Tire_Architecture.Data
{
    public class StudentDBContext:DbContext
    {
        public StudentDBContext(DbContextOptions options):base(options)
        {
            
        }

        public DbSet<Student> students { get; set; }
    }
}
