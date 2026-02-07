namespace EFCoreTutorial.Models
{
    public class Project : BaseModel
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public ICollection<EmployeeProject> EmployeeProjects { get; set; }   
    }
}
