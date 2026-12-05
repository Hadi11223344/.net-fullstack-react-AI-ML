using EmployeeManagement.Interfaces;
namespace EmployeeManagement.Models;

public class FullTimeEmployee : Employee, IPayable{
    
    public decimal MonthlySalary {get;private set;}

    public FullTimeEmployee(
        int id,
        string name,
        string department,
        decimal monthlySalary
    ) : base(id, name, department)
    {
        if (monthlySalary < 0)
            throw new ArgumentException("SALARY CANNOT BE NEGATIVE.");
        MonthlySalary = monthlySalary;
    }
    public override decimal CalculateSalary()
    {
        return MonthlySalary;
    }
    public decimal CalculatePayment()
    {
        return CalculateSalary();
    }
    public override string GetEmployeeType()
    {
        return "Full-Time";
    }
}