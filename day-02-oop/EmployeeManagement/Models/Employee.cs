namespace EmployeeManagement.Models;

public abstract class Employee
{
    public int Id {get;private set;}
    public string Name {get; private set;}
    public string Department {get;private set;}
    protected Employee(int id, string name,string department)
    {
        if (id <= 0)
            throw new ArgumentException("INVALID EMPLOYEE ID.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("NAME IS REQUIRED.");

        if(string.IsNullOrWhiteSpace(department))
            throw new ArgumentException("DEPARTMENT IS REQUIRED.");

        Id = id;
        Name = name;
        Department = department;
    }
    public abstract decimal CalculateSalary();
    public virtual string GetEmployeeType()
    {
        return "General Employee";
    }
    public override string ToString()
    {
        return $"{Id} | {Name} | {Department} | {GetEmployeeType()}";
    }
}