using EmployeeManagement.Interfaces;
namespace EmployeeManagement.Models;

public class ContractEmployee : Employee, IPayable
{
    public decimal HourlyRate {get;private set;}

    public int HoursWorked{get;private set;}

    public ContractEmployee(
        int id,
        string name,
        string department,
        decimal hourlyRate,
        int hoursWorked
    ): base(id, name, department)
    {
        if (hourlyRate < 0)
            throw new ArgumentException("Hourly rate cannot be negative.");
        if( hoursWorked < 0)
            throw new ArgumentException("Hours worked cannot be negative.");

        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;

    }

    public override decimal CalculateSalary()
    {
        return HoursWorked*HourlyRate;   
    }
    public decimal CalculatePayment()
    {
        return CalculateSalary();
    }
    public override string GetEmployeeType()
    {
        return "Contract";
    }
}   