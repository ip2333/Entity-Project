using EmployeeManagementApp.Data;
using EmployeeManagementApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementApp.Services
{
    public class ConsoleAppService
    {
        public void Run()
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("===== Employee Management App =====");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Display All Employees");
                Console.WriteLine("3. Add Department");
                Console.WriteLine("4. Display All Departments");
                Console.WriteLine("5. Add Project");
                Console.WriteLine("6. Display All Projects");
                Console.WriteLine("7. Assign Employee to Project");
                Console.WriteLine("8. Edit Employee");
                Console.WriteLine("9. Delete Employee");
                Console.WriteLine("10. Edit Department");
                Console.WriteLine("11. Delete Department");
                Console.WriteLine("12. Edit Project");
                Console.WriteLine("13. Delete Project");
                Console.WriteLine("14. Exit");
                Console.Write("Choose an option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddEmployee(); break;
                    case "2": DisplayEmployees(); break;
                    case "3": AddDepartment(); break;
                    case "4": DisplayDepartments(); break;
                    case "5": AddProject(); break;
                    case "6": DisplayProjects(); break;
                    case "7": AssignEmployeeToProject(); break;
                    case "8": EditEmployee(); break;
                    case "9": DeleteEmployee(); break;
                    case "10": EditDepartment(); break;
                    case "11": DeleteDepartment(); break;
                    case "12": EditProject(); break;
                    case "13": DeleteProject(); break;
                    case "14": exit = true; break;
                    default: Console.WriteLine("Invalid choice."); break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                }
            }
        }

        void AddEmployee()
        {
            using var context = new AppDbContext();

            Console.Write("Employee ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Salary: ");
            double salary = double.Parse(Console.ReadLine());

            Console.Write("Department ID: ");
            int deptId = int.Parse(Console.ReadLine());

            var department = context.Departments.Find(deptId);
            if (department == null)
            {
                Console.WriteLine("❌ Department not found. Please add the department first.");
                return;
            }

            var existing = context.Employees.Find(id);
            if (existing != null)
            {
                Console.WriteLine("❌ Employee ID already exists.");
                return;
            }

            var emp = new Employee
            {
                EmployeeId = id,
                Name = name,
                Age = age,
                Salary = salary,
                DepartmentId = deptId
            };

            context.Employees.Add(emp);
            context.SaveChanges();
            Console.WriteLine("✅ Employee added.");
        }


        void DisplayEmployees()
        {
            using var context = new AppDbContext();
            var employees = context.Employees.Include(e => e.Department).Include(e => e.EmployeeProjects).ThenInclude(ep => ep.Project).ToList();

            if (employees.Count == 0) { Console.WriteLine("No employees found."); return; }

            foreach (var e in employees)
            {
                var dept = e.Department?.Name ?? "None";
                var projects = string.Join(", ", e.EmployeeProjects.Select(p => p.Project.Title));
                Console.WriteLine($"[{e.EmployeeId}] {e.Name}, Age: {e.Age}, Salary: {e.Salary}, Dept: {dept}, Projects: {projects}");
            }
        }

        void AddDepartment()
        {
            using var context = new AppDbContext();
            Console.Write("Department Name: "); var name = Console.ReadLine();
            context.Departments.Add(new Department { Name = name });
            context.SaveChanges(); Console.WriteLine("Department added.");
        }

        void DisplayDepartments()
        {
            using var context = new AppDbContext();
            var departments = context.Departments.Include(d => d.Employees).ToList();

            if (departments.Count == 0) { Console.WriteLine("No departments found."); return; }

            foreach (var d in departments)
                Console.WriteLine($"[{d.DepartmentId}] {d.Name} (Employees: {d.Employees.Count})");
        }

        void AddProject()
        {
            using var context = new AppDbContext();
            Console.Write("Project Title: "); var title = Console.ReadLine();
            context.Projects.Add(new Project { Title = title });
            context.SaveChanges(); Console.WriteLine("Project added.");
        }

        void DisplayProjects()
        {
            using var context = new AppDbContext();
            var projects = context.Projects.Include(p => p.EmployeeProjects).ThenInclude(ep => ep.Employee).ToList();

            if (projects.Count == 0) { Console.WriteLine("No projects found."); return; }

            foreach (var p in projects)
            {
                var employees = string.Join(", ", p.EmployeeProjects.Select(ep => ep.Employee.Name));
                Console.WriteLine($"[{p.ProjectId}] {p.Title} - Employees: {employees}");
            }
        }

        void AssignEmployeeToProject()
        {
            using var context = new AppDbContext();
            Console.Write("Employee ID: "); var empId = int.Parse(Console.ReadLine());
            Console.Write("Project ID: "); var projId = int.Parse(Console.ReadLine());
            context.EmployeeProjects.Add(new EmployeeProject { EmployeeId = empId, ProjectId = projId });
            context.SaveChanges(); Console.WriteLine("Employee assigned to project.");
        }

        void EditEmployee()
        {
            using var context = new AppDbContext();
            Console.Write("Employee ID to edit: "); var id = int.Parse(Console.ReadLine());
            var emp = context.Employees.Find(id); if (emp == null) { Console.WriteLine("Not found."); return; }

            Console.Write($"New Name ({emp.Name}): "); emp.Name = Console.ReadLine();
            Console.Write($"New Age ({emp.Age}): "); emp.Age = int.Parse(Console.ReadLine());
            Console.Write($"New Salary ({emp.Salary}): "); emp.Salary = double.Parse(Console.ReadLine());
            Console.Write($"New Department ID ({emp.DepartmentId}): "); emp.DepartmentId = int.Parse(Console.ReadLine());
            context.SaveChanges(); Console.WriteLine("Employee updated.");
        }

        void DeleteEmployee()
        {
            using var context = new AppDbContext();
            Console.Write("Employee ID to delete: "); var id = int.Parse(Console.ReadLine());
            var emp = context.Employees.Include(e => e.EmployeeProjects).FirstOrDefault(e => e.EmployeeId == id);
            if (emp == null) { Console.WriteLine("Not found."); return; }
            context.EmployeeProjects.RemoveRange(emp.EmployeeProjects);
            context.Employees.Remove(emp); context.SaveChanges(); Console.WriteLine("Deleted.");
        }

        void EditDepartment()
        {
            using var context = new AppDbContext();
            Console.Write("Department ID to edit: "); var id = int.Parse(Console.ReadLine());
            var dept = context.Departments.Find(id); if (dept == null) { Console.WriteLine("Not found."); return; }
            Console.Write($"New Name ({dept.Name}): "); dept.Name = Console.ReadLine();
            context.SaveChanges(); Console.WriteLine("Updated.");
        }

        void DeleteDepartment()
        {
            using var context = new AppDbContext();
            Console.Write("Department ID to delete: "); var id = int.Parse(Console.ReadLine());
            var dept = context.Departments.Include(d => d.Employees).FirstOrDefault(d => d.DepartmentId == id);
            if (dept == null) { Console.WriteLine("Not found."); return; }
            if (dept.Employees.Any()) { Console.WriteLine("Has employees. Can't delete."); return; }
            context.Departments.Remove(dept); context.SaveChanges(); Console.WriteLine("Deleted.");
        }

        void EditProject()
        {
            using var context = new AppDbContext();
            Console.Write("Project ID to edit: "); var id = int.Parse(Console.ReadLine());
            var proj = context.Projects.Find(id); if (proj == null) { Console.WriteLine("Not found."); return; }
            Console.Write($"New Title ({proj.Title}): "); proj.Title = Console.ReadLine();
            context.SaveChanges(); Console.WriteLine("Updated.");
        }

        void DeleteProject()
        {
            using var context = new AppDbContext();
            Console.Write("Project ID to delete: "); var id = int.Parse(Console.ReadLine());
            var proj = context.Projects.Include(p => p.EmployeeProjects).FirstOrDefault(p => p.ProjectId == id);
            if (proj == null) { Console.WriteLine("Not found."); return; }
            context.EmployeeProjects.RemoveRange(proj.EmployeeProjects);
            context.Projects.Remove(proj); context.SaveChanges(); Console.WriteLine("Deleted.");
        }
    }
}