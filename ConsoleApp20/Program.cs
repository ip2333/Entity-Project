using EmployeeManagementApp.Data;
using EmployeeManagementApp.Services;

class Program
{
    static void Main()
    {
        using (var context = new AppDbContext())
        {
            context.Database.EnsureCreated();
        }

        var app = new ConsoleAppService();
        app.Run();
    }
}
