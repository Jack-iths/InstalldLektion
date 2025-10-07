using System;
using System.Collections.Generic;

namespace TestFörFolkAnvänderAi;

class Program
{
    static void Main(string[] args)
    {
        var name = "";
        decimal salary = 0;
        var workTime = 0;

        salary = 20;
        name = "Kalle";
        workTime = 20;

        if (workTime > 4)
        {
            salary *= 1.10m;
        }

        var employees = new List<BaseEmployee>();
        var e1 = new Employee("Jack", 100m, true);
        var e2 = new Employee("Sebba", 50m, false);
        var e3 = new Employee("Max", 70m, true);

        employees.Add(e1);
        employees.Add(e2);
        employees.Add(e3);

        foreach (var e in employees)
        {
            Console.WriteLine(e);
        }

        for (var i = 0; i < employees.Count; i++)
        {
            Console.WriteLine(employees[i]);
        }

        Console.WriteLine($"{name} - {workTime} - {salary}");

        while (true)
        {
            Console.WriteLine("Salary menu");
            Console.WriteLine($"[1]. Add employee");
            Console.WriteLine($"[2]. List Employees");
            Console.WriteLine($"[3]. Find employee");
            Console.WriteLine($"[4]. Pay salary");
            Console.WriteLine($"[5]. Remove employee");
            Console.WriteLine($"[9]. Quit");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    string employeeName;
                    decimal employeeSalary;
                    bool employeeSeniority = false;
                    string employeeRole;

                    Console.WriteLine("Whats the employee name?");
                    employeeName = Console.ReadLine();
                    Console.WriteLine("Whats the role of the employee?");
                    Console.WriteLine("1. Administrator");
                    Console.WriteLine("2. CourseAdministrator");
                    Console.WriteLine("3. Teacher");
                    Console.WriteLine("4. Employee");
                    var roleChoice = Console.ReadLine();

                    Console.WriteLine("Whats the employee salary?");
                    if (
                        !decimal.TryParse(Console.ReadLine(), out employeeSalary)
                        || employeeSalary < 0
                    )
                    {
                        Console.WriteLine("Invalid salary. Setting salary to 0.");
                        employeeSalary = 0;
                    }

                    switch (roleChoice)
                    {
                        case "1":
                            employeeRole = "Administrator";
                            Console.WriteLine("Which department does the administrator work in?");
                            var department = Console.ReadLine();
                            employees.Add(
                                new Administrator(employeeName, employeeSalary, department)
                            );
                            break;
                        case "2":
                            employeeRole = "CourseAdministrator";
                            Console.WriteLine(
                                "How many active courses does the course administrator manage?"
                            );
                            var activeCourses = Console.ReadLine();
                            employees.Add(
                                new CourseAdministrator(employeeName, employeeSalary)
                                {
                                    ActiveCourses = activeCourses,
                                }
                            );
                            break;
                        case "3":
                            employeeRole = "Teacher";
                            Console.WriteLine("What subjects does the teacher teach?");
                            var subjects = Console.ReadLine();
                            Console.WriteLine("How many classes per week?");
                            var classesPerWeek = Console.ReadLine();
                            employees.Add(
                                new Teacher(employeeName, employeeSalary)
                                {
                                    Subjects = subjects,
                                    ClassesPerWeek = classesPerWeek,
                                }
                            );
                            break;
                        default:
                            employeeRole = "Employee";
                            Console.WriteLine("Is the employee a senior? Yes / no");
                            string seniorInput = Console.ReadLine();
                            employeeSeniority = seniorInput?.Trim().ToLower() == "yes";
                            employees.Add(
                                new Employee(employeeName, employeeSalary, employeeSeniority)
                            );
                            break;
                    }
                    break;
                case "2":
                    foreach (var e in employees)
                    {
                        Console.WriteLine(e);
                    }
                    break;
                case "3":
                    Console.WriteLine("Enter employee name to find:");
                    var searchName = Console.ReadLine();
                    var foundEmployee = employees.Find(e =>
                        e.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase)
                    );
                    if (foundEmployee != null)
                    {
                        Console.WriteLine("Employee found: " + foundEmployee);
                    }
                    else
                    {
                        Console.WriteLine("Employee not found.");
                    }
                    break;
                case "4":
                    foreach (var e in employees)
                    {
                        Console.WriteLine($"Paying {e.Name} a salary of {e.CalculateSalary()}");
                    }
                    break;
                case "5":
                    Console.WriteLine("Enter employee name to remove:");
                    var removeName = Console.ReadLine();
                    var employeeToRemove = employees.Find(e =>
                        e.Name.Equals(removeName, StringComparison.OrdinalIgnoreCase)
                    );
                    if (employeeToRemove != null)
                    {
                        employees.Remove(employeeToRemove);
                        Console.WriteLine("Employee removed: " + employeeToRemove.Name);
                    }
                    else
                    {
                        Console.WriteLine("Employee not found.");
                    }
                    break;
                case "9":
                    return;
                default:
                    Console.WriteLine("Invalid choice, please try again.");
                    break;
            }
        }
    }
}
