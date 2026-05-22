using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seasharp
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }

        public string Department { get; set; }
    }
    internal class ListofObjects
    {
        public void listOperation()
        {
            List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "John", Salary = 50000, Department = "HR"},
            new Employee { Id = 2, Name = "David", Salary = 70000, Department = "Admin" },
            new Employee { Id = 3, Name = "Sam", Salary = 60000, Department = "IT" }
        };

            var highestSalaryEmployees = employees.OrderByDescending(x => x.Salary).
                Select(x => new { x.Id,x.Name }).ToList();
            foreach (var employee in employees)
            {
                Console.WriteLine($"employee id : {employee.Id}  employee name : {employee.Name}");
            }

            var result = employees.Where(x => x.Salary > 50000).ToList();

            //result.ForEach(x => Console.WriteLine(x.Name));

            Console.WriteLine("employees from IT department");

            var employeefromIT = employees.Where(x => x.Department == "IT").Select(x => x.Name);

            foreach (var item in employeefromIT)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("department wise employees");
            var departmentwiseemployee = employees
            .GroupBy(x => x.Department)
            .Select(g => new
            {
                Department = g.Key,
                Count = g.Count(),
                Employees = g.Select(x => x.Name)
            });

            foreach (var item in departmentwiseemployee)
            {
                Console.WriteLine($"department name : {item.Department} \n count : {item.Count} " +
                    $"\n employees : {string.Join(", ", item.Employees)}");
            }


        }

    }
}
