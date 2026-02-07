namespace EFCoreTutorial.Models
{
    public class EmployeeDetails : BaseModel
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public int EmployeeId { get; set; } // Foreign Key
        public Employee Employee { get; set; } // Reference Navigation Property

    }
}
