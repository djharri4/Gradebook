using Microsoft.EntityFrameworkCore;


namespace Gradebook
{
    public class GradebookContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseMySql(
                "server=localhost;database=gradebookdb;user=root;password=Triplets03!!;",
                new MySqlServerVersion(new Version(9, 0, 0))
            );
        }
    }
}
