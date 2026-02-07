using EFCoreTutorial.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
namespace EFCoreTutorial.Data
{
    public class AppDbContext : DbContext
    {
        private readonly string _connStr; 
        public AppDbContext() 
        {
            _connStr = "Data Source=localhost\\SQLEXPRESS03;Initial Catalog=EmployeeMngt_EFCorePractice;Integrated Security=True;Encrypt=False";
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           optionsBuilder.UseSqlServer(_connStr)
                .LogTo(LogDBAction);
        }


        private void LogDBAction(string query)
        {
            Console.WriteLine(query);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // simple example of one to one relationship using fluentAPI
            //modelBuilder.Entity<EmployeeDetails>().
            //     HasOne(e => e.Employee)
            //    .WithOne(d => d.EmployeeDetails)
            //    .HasForeignKey<EmployeeDetails>(w => w.EmployeeId);


            // This means we are adding primary key for Employee Project table with composite primary key
            modelBuilder.Entity<EmployeeProject>().HasKey(e => new { e.ProjectId, e.EmployeeId });




            modelBuilder.Entity<EmployeeProject>().
                  HasOne(ep => ep.Employee)
                .WithMany(ep => ep.EmployeeProjects)
                .HasForeignKey(e => e.EmployeeId);

            modelBuilder.Entity<Employee>()
                .HasMany(ep => ep.EmployeeProjects)
                .WithOne(ep => ep.Employee)
                .HasForeignKey(e => e.EmployeeId);

            modelBuilder.Entity<Project>()
                .HasMany(ep => ep.EmployeeProjects)
                .WithOne(ep => ep.Project)
                .HasForeignKey(e => e.ProjectId);
                
                    
            
            //modelBuilder.Entity<EmployeeProject>().
            //    HasOne(ep => ep.Project)
            //    .WithMany(ep => ep.EmployeeProjects)
            //    .HasForeignKey(ep => ep.ProjectId);  

            //modelBuilder.Entity<EmployeeProject>()
            //    .HasOne(ep => ep.Employee)
            //    .withf


                
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<EmployeeDetails> EmployeeDetails { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<EmployeeProject> EmployeeProjects { get; set; }
    }
}
