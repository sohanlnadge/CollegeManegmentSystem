using CollegeWebApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegeWebApplication1.Data
{
    public class CollegeDBContext: DbContext
    {
        public CollegeDBContext(DbContextOptions<CollegeDBContext> options) : base(options)
        {
        }
        public DbSet<StudentInfo> StudentInfos { get; set; }

    }
}
