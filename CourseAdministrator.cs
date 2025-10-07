namespace TestFörFolkAnvänderAi;

public class CourseAdministrator : BaseEmployee
{
    public string ActiveCourses { get; set; }

    public CourseAdministrator(string name, decimal baseSalary)
        : base(name, baseSalary, "CourseAdministrator") { }

    public override decimal CalculateSalary()
    {
        return BaseSalary * 1.2m;
    }
}
