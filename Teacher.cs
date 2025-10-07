namespace TestFörFolkAnvänderAi;

public class Teacher : BaseEmployee
{
    public string Subjects { get; set; }
    public string ClassesPerWeek { get; set; }

    public Teacher(string name, decimal baseSalary)
        : base(name, baseSalary, "Teacher") { }

    public override decimal CalculateSalary()
    {
        return BaseSalary * 1.5m;
    }
}
