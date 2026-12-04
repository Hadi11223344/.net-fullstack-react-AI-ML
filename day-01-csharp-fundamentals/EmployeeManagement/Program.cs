
using EmployeeManagement;

List<Employee> employees = new();

while (true)
{
    Console.WriteLine("\n=== Employee Management ===");
    Console.WriteLine("1. Add Employee");
    Console.WriteLine("2. View Employees");
    Console.WriteLine("3. Search Employee");
    Console.WriteLine("4. Update Salary");
    Console.WriteLine("5. Delete Employee");
    Console.WriteLine("6. Filter by Department");
    Console.WriteLine("7. High Salary Employees");
    Console.WriteLine("8. Average Salary");
    Console.WriteLine("9. Exit");

    Console.Write("Choose an option: ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddEmployee();
            break;

        case "2":
            ViewEmployees();
            break;

        case "3":
            SearchEmployee();
            break;

        case "4":
            UpdateSalary();
            break;

        case "5":
            DeleteEmployee();
            break;

        case "6":
            FilterByDepartment();
            break;

        case "7":
            ShowHighSalaryEmployees();
            break;

        case "8":
            ShowAverageSalary();
            break;

        case "9":
            Console.WriteLine("Goodbye!");
            return;

        default:
            Console.WriteLine("Invalid option. Try again.");
            break;
    }
}

// 1. Add Employee
void AddEmployee()
{
    string name;

    do
    {
        Console.Write("Enter name: ");
        name = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
            Console.WriteLine("Name cannot be empty.");

    } while (string.IsNullOrWhiteSpace(name));

    string department;

    do
    {
        Console.Write("Enter department: ");
        department = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(department))
            Console.WriteLine("Department cannot be empty.");

    } while (string.IsNullOrWhiteSpace(department));

    int id;

    while (true)
    {
        Console.Write("Enter ID: ");

        if (int.TryParse(Console.ReadLine(), out id) && id > 0)
        {
            if (employees.Any(e => e.Id == id))
            {
                Console.WriteLine("ID already exists. Enter a different ID.");
            }
            else
            {
                break;
            }
        }
        else
        {
            Console.WriteLine("Invalid ID. Enter a positive integer.");
        }
    }

    decimal salary;

    while (true)
    {
        Console.Write("Enter salary: ");

        if (decimal.TryParse(Console.ReadLine(), out salary) && salary >= 0)
        {
            break;
        }

        Console.WriteLine("Invalid salary. Enter a non-negative number.");
    }

    Employee employee = new()
    {
        Id = id,
        Name = name,
        Department = department,
        Salary = salary
    };

    employees.Add(employee);

    Console.WriteLine("Employee added successfully!");
}

// 2. View Employees
void ViewEmployees()
{
    if (employees.Count == 0)
    {
        Console.WriteLine("No employees found.");
        return;
    }

    Console.WriteLine("\n--- Employee List ---");

    foreach (Employee e in employees)
    {
        Console.WriteLine(
            $"ID: {e.Id} | Name: {e.Name} | Department: {e.Department} | Salary: {e.Salary:N2}"
        );
    }
}

// 3. Search Employee
void SearchEmployee()
{
    Console.Write("Enter employee ID to search: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    Employee? employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee is not null)
    {
        Console.WriteLine(
            $"ID: {employee.Id} | Name: {employee.Name} | Department: {employee.Department} | Salary: {employee.Salary:N2}"
        );
    }
    else
    {
        Console.WriteLine("Employee not found.");
    }
}

// 4. Update Salary
void UpdateSalary()
{
    Console.Write("Enter employee ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    Employee? employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee is null)
    {
        Console.WriteLine("Employee not found.");
        return;
    }

    decimal newSalary;

    while (true)
    {
        Console.Write("Enter new salary: ");

        if (decimal.TryParse(Console.ReadLine(), out newSalary) && newSalary >= 0)
        {
            break;
        }

        Console.WriteLine("Invalid salary. Enter a non-negative number.");
    }

    employee.Salary = newSalary;

    Console.WriteLine("Salary updated successfully!");
}

// 5. Delete Employee
void DeleteEmployee()
{
    Console.Write("Enter employee ID to delete: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    Employee? employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee is null)
    {
        Console.WriteLine("Employee not found.");
        return;
    }

    employees.Remove(employee);

    Console.WriteLine("Employee deleted successfully!");
}

// 6. Filter by Department
void FilterByDepartment()
{
    Console.Write("Enter department: ");

    string department = Console.ReadLine()?.Trim() ?? "";

    var filteredEmployees = employees
        .Where(e => e.Department.Equals(
            department,
            StringComparison.OrdinalIgnoreCase))
        .ToList();

    if (filteredEmployees.Count == 0)
    {
        Console.WriteLine("No employees found in this department.");
        return;
    }

    foreach (Employee e in filteredEmployees)
    {
        Console.WriteLine(
            $"ID: {e.Id} | Name: {e.Name} | Department: {e.Department} | Salary: {e.Salary:N2}"
        );
    }
}

// 7. High Salary Employees
void ShowHighSalaryEmployees()
{
    decimal threshold;

    while (true)
    {
        Console.Write("Enter salary threshold: ");

        if (decimal.TryParse(Console.ReadLine(), out threshold) && threshold >= 0)
        {
            break;
        }

        Console.WriteLine("Invalid threshold.");
    }

    var highSalaryEmployees = employees
        .Where(e => e.Salary > threshold)
        .OrderByDescending(e => e.Salary)
        .ToList();

    if (highSalaryEmployees.Count == 0)
    {
        Console.WriteLine("No employees found above this threshold.");
        return;
    }

    foreach (Employee e in highSalaryEmployees)
    {
        Console.WriteLine($"{e.Name} - {e.Salary:N2}");
    }
}

// 8. Average Salary
void ShowAverageSalary()
{
    if (employees.Count == 0)
    {
        Console.WriteLine("No employees available to calculate average salary.");
        return;
    }

    decimal averageSalary = employees.Average(e => e.Salary);

    Console.WriteLine($"Average Salary: {averageSalary:N2}");
}
