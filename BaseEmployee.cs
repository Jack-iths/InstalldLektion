// csharp
namespace TestFörFolkAnvänderAi;

public abstract class BaseEmployee
{
    public string Name { get; set; }
    public decimal BaseSalary { get; set; }
    public string role { get; set; }

    public BaseEmployee(string name, decimal baseSalary, string role)
    {
        Name = name;
        BaseSalary = baseSalary;
        this.role = role;
    }

    public abstract decimal CalculateSalary();

    public override string ToString()
    {
        return $"{Name} is a {role} and his Base salary is {BaseSalary} and has calculated salary of {CalculateSalary()}";
    }
}
