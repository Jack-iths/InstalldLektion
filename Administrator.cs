namespace TestFörFolkAnvänderAi;

public class Administrator : BaseEmployee
{
    public string Department { get; set; }

    public Administrator(string name, decimal baseSalary, string department)
        : base(name, baseSalary, "Administrator")
    {
        this.Department = department;
    }

    public override decimal CalculateSalary()
    {
        return BaseSalary * 1.1m;
    }
}
