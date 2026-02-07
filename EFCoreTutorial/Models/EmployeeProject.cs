using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreTutorial.Models
{
    public class EmployeeProject : BaseModel
    {
        public int EmployeeId { get; set; } // foreign key for employee.Id
        public Employee Employee { get; set; }
        public int ProjectId { get; set; } // foreign key for project.Id
        public Project Project { get; set; }
    }
}
