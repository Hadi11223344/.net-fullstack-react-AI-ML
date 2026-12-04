namespace EmployeeManagement;

public class Employee
{
    public int Id {get;set;}
    public string Name {get;set;} = string.Empty;
    public string Department {get;set;} = string.Empty;
    public decimal Salary {get;set;}

    public override string ToString()
    {
        return $"ID: {Id}, Name: {Name}, " +
         $"Department: {Department}, Salary: {Salary}";
    }
}