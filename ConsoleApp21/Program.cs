using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Задание 1
        List<Firm> firms = GetFirms();

       
        var all = from f in firms select f;

       
        var food = from f in firms
                   where f.Name.Contains("Food")
                   select f;

       
        var marketing = from f in firms
                        where f.Profile == "Marketing"
                        select f;

        var marketingIT = from f in firms
                          where f.Profile == "Marketing" || f.Profile == "IT"
                          select f;

     
        var more100 = from f in firms
                      where f.EmployeesCount > 100
                      select f;

      
        var range = from f in firms
                    where f.EmployeesCount >= 100 && f.EmployeesCount <= 300
                    select f;

       
        var london = from f in firms
                     where f.Address == "London"
                     select f;

    
        var whiteDirector = from f in firms
                            where f.Director.Contains("White")
                            select f;

       
        var old = from f in firms
                  where (DateTime.Now - f.Founded).TotalDays > 365 * 2
                  select f;

  
        var days123 = from f in firms
                      where (DateTime.Now - f.Founded).TotalDays == 123
                      select f;

        var blackWhite = from f in firms
                         where f.Director.Contains("Black") && f.Name.Contains("White")
                         select f;

        Console.WriteLine("Задание 1 выполнено");


        // Задание 2
        var all2 = firms.Select(f => f);
        var food2 = firms.Where(f => f.Name.Contains("Food"));
        var marketing2 = firms.Where(f => f.Profile == "Marketing");
        var marketingIT2 = firms.Where(f => f.Profile == "Marketing" || f.Profile == "IT");
        var more100_2 = firms.Where(f => f.EmployeesCount > 100);
        var range2 = firms.Where(f => f.EmployeesCount >= 100 && f.EmployeesCount <= 300);
        var london2 = firms.Where(f => f.Address == "London");
        var whiteDirector2 = firms.Where(f => f.Director.Contains("White"));
        var old2 = firms.Where(f => (DateTime.Now - f.Founded).TotalDays > 365 * 2);
        var days123_2 = firms.Where(f => (DateTime.Now - f.Founded).TotalDays == 123);
        var blackWhite2 = firms.Where(f => f.Director.Contains("Black") && f.Name.Contains("White"));

        Console.WriteLine("Задание 2 выполнено");


        // Задание 3
        var employeesAll = firms.SelectMany(f => f.Employees);

        var empSalary = firms.SelectMany(f => f.Employees)
                             .Where(e => e.Salary > 2000);

        var managers = firms.SelectMany(f => f.Employees)
                            .Where(e => e.Position == "Manager");

        var phone23 = firms.SelectMany(f => f.Employees)
                           .Where(e => e.Phone.StartsWith("23"));

        var emailDi = firms.SelectMany(f => f.Employees)
                           .Where(e => e.Email.StartsWith("di"));

        var lionel = firms.SelectMany(f => f.Employees)
                          .Where(e => e.FullName.Contains("Lionel"));

        Console.WriteLine("Задание 3 выполнено");


        // Задание 4
        int[] numbers = { 121, 75, 81 };

        var sortedDesc = numbers
            .OrderByDescending(x => SumDigits(x));

        Console.WriteLine(string.Join(" ", sortedDesc));
    }

    static int SumDigits(int n)
    {
        return n.ToString().Sum(c => c - '0');
    }

    static List<Firm> GetFirms()
    {
        return new List<Firm>
        {
            new Firm
            {
                Name = "Food Market",
                Founded = DateTime.Now.AddYears(-3),
                Profile = "Marketing",
                Director = "John White",
                EmployeesCount = 150,
                Address = "London",
                Employees = new List<Employee>
                {
                    new Employee("Lionel Messi", "Manager", "231234", "di1@mail.com", 3000)
                }
            },
            new Firm
            {
                Name = "White IT",
                Founded = DateTime.Now.AddDays(-123),
                Profile = "IT",
                Director = "Mike Black",
                EmployeesCount = 50,
                Address = "Kyiv",
                Employees = new List<Employee>
                {
                    new Employee("Anna Smith", "Developer", "231111", "di2@mail.com", 2500)
                }
            }
        };
    }
}

// Задание 1 
class Firm
{
    public string Name { get; set; }
    public DateTime Founded { get; set; }
    public string Profile { get; set; }
    public string Director { get; set; }
    public int EmployeesCount { get; set; }
    public string Address { get; set; }

    public List<Employee> Employees { get; set; } = new List<Employee>();
}

//Задание 3
class Employee
{
    public string FullName { get; set; }
    public string Position { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public double Salary { get; set; }

    public Employee(string name, string pos, string phone, string email, double salary)
    {
        FullName = name;
        Position = pos;
        Phone = phone;
        Email = email;
        Salary = salary;
    }
}