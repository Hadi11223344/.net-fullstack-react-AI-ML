using EmployeeManagement.Models;
namespace EmployeeManagement.Services;


public class EmployeeService
{
    private readonly List<Employee> _employees = new();

    public void AddEmployee(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        if(_employees.Any(e=>e.Id == employee.Id))
        {
            throw new InvalidOperationException(
                "Employee ID already exists."
            );

        }
        _employees.Add(employee);
    }

    public List<Employee> GetAllEmployees()
    {
        return _employees.ToList();
    }
    public Employee? GetEmployeeById(int id)
    {
        return _employees.FirstOrDefault(e=>e.Id == id);

    }
    public decimal CalculateTotalPayroll()
    {
        return _employees.Sum(e=>e.CalculateSalary());
    }
    public List<Employee> GetAllEmployeesWithSalaryThreshold(decimal threshold)
    {
        return _employees.Where(e=>e.CalculateSalary()>threshold).ToList();
    }

    public List<Employee> GetEmployeesByDepartment(string department)
    {
        if(string.IsNullOrWhiteSpace(department))
            return new List<Employee>();

        return _employees.Where(e=>string.Equals(
            e.Department,
            department.Trim(),
            StringComparison.OrdinalIgnoreCase
        )).ToList();
    }

    public decimal? AverageSalary()
    {
        if (_employees.Count == 0)
            return null;
        
        return _employees.Average(e=>e.CalculateSalary());
    }
}