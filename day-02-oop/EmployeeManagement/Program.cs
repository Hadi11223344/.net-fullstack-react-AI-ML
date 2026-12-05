using EmployeeManagement.Models;
using EmployeeManagement.Services;

var employeeService = new EmployeeService();

try
{
    employeeService.AddEmployee(
        new FullTimeEmployee(1,"Ali","Engineering",100000)

    );
    employeeService.AddEmployee(
        new ContractEmployee(2,"Ahmad","Design",2000,40)
    );
    Console.WriteLine("EMPLOYEE DIRECTORY");
    Console.WriteLine("------------------");

    foreach (var employee in employeeService.GetAllEmployees())
    {
        Console.WriteLine(employee);
        Console.WriteLine($"Monthly Payment: {employee.CalculateSalary():C}");
        Console.WriteLine();
    }

    Console.WriteLine(
        $"Total Monthly Payroll: {employeeService.CalculateTotalPayroll():C}"
    );

}catch(Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}