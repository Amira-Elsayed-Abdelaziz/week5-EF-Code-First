using Microsoft.EntityFrameworkCore;
using week5_EF_Code_First.Models;

namespace week5_EF_Code_First.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) 
        { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<EmployeeProject>().HasKey(ep => new { ep.EmployeeId, ep.ProjectId });
        }
        public virtual DbSet<Employee>Employees { get; set; }
        public virtual DbSet<Project> Projects { get; set; }
        public virtual DbSet<Department> Departments { get; set; } 
        public virtual DbSet<EmployeeProject> EmployeeProjects { get; set; }

    }
}
