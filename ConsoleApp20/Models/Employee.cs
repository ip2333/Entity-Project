namespace EmployeeManagementApp.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }

        public int? DepartmentId { get; set; }
        public Department Department { get; set; }

        public List<EmployeeProject> EmployeeProjects { get; set; } = new();
    }
}