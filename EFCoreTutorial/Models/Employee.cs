using System.ComponentModel.DataAnnotations;

namespace EFCoreTutorial.Models
{
    public class Employee : BaseModel
    {
        [Key] // we can use [key] attribute or {className}Id => for primary key or else if the Property name is Id it will also be fine. or else we can configure using FluentAPI
        public int EmployeeId { get; set; }
        public string EmpFirstName { get; set; }    
        public string EmpLastName { get; set; }
        public long EmpSalary { get; set; }
        public EmployeeDetails EmployeeDetails { get; set; } // Reference Navigation to dependent entity - EmployeeDetails
        public int? ManagerId { get; set; } // Foreign Key property 
        public Manager Manager { get; set; } // Navigation Property to represent the manager
        public ICollection<EmployeeProject> EmployeeProjects { get; set; }
    }
}
