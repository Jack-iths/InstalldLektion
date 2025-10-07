// csharp

namespace TestFörFolkAnvänderAi;

public class Employee : BaseEmployee
{
    public bool IsSenior { get; set; }

    public Employee(string name, decimal baseSalary, bool isSenior)
        : base(name, baseSalary, "Employee")
    {
        IsSenior = isSenior;
    }

    public override decimal CalculateSalary()
    {
        return BaseSalary * (IsSenior ? 2.0m : 1.0m);
    }

    public override string ToString()
    {
        return $"{Name} is a {role} and his Base salary is {BaseSalary} total salary = {CalculateSalary()} ";
    }
}
