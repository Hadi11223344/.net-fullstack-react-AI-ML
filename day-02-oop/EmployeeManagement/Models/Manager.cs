using EmployeeManagement.Interfaces;
namespace EmployeeManagement.Models;


public class Manager: Employee, IPayable{
    
    public int TeamSize{get;private set;}
    public decimal MonthlySalary {get;private set;}

    private const decimal AllowancePerTeamMember = 10000m;

    public Manager(
        int id,
        string name,
        string department,
        int teamSize,
        decimal monthlySalary
    ): base(id, name, department)
    {
        if (monthlySalary < 0)
        {
            throw new ArgumentException(
                "Salary cannot be negative.",
                nameof(monthlySalary)
            );
        }
        if (teamSize < 1)
            throw new ArgumentOutOfRangeException(
                nameof(teamSize),
                "Team size must greater than or equal to 1.");
        
        TeamSize = teamSize;
        MonthlySalary = monthlySalary;
    }

    public override decimal CalculateSalary()
    {
        return MonthlySalary + TeamSize * AllowancePerTeamMember;
    }

    public decimal CalculatePayment()
    {

        return CalculateSalary();
    }

    public override string GetEmployeeType()
    {
        return "Manager";
    }
    public void UpdateSalary(decimal salary)
    {
        if (salary < 0)
            throw new ArgumentException(
                "Salary cannot be negative."
            );

        MonthlySalary = salary;
    }



}