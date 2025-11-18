using System;
using System.Collections.Generic;
using System.Linq;

namespace AssignmentTwo
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>()
            {
                new Employee(1, "Ifeanyi", "C#", 170000),
                new Employee(2, "Chioma", "HR", 95000),
                new Employee(3, "Charlie", "IT", 90000),
                new Employee(4, "Chika", "FrontOffice",72000),
                new Employee(5, "Henry", "Chef", 150000)
            };

            var itEmployees = from emp in employees
                              where emp.Name == "IT"
                              select emp;
            Console.WriteLine("=== IT Employees ===");
            foreach (var emp in itEmployees)
                Console.WriteLine(emp);


            var orderBySalary = employees
                .OrderByDescending(emp => emp.Salary);

            Console.WriteLine("\n=== Employees Ordered by Salary (Desc) ===");
            foreach (var emp in orderBySalary)
                Console.WriteLine(emp);

            var groupedByDept = employees
                .GroupBy(e => e.Department);

            Console.WriteLine("\nEmployees Grouped by Department ===");
            foreach (var group in groupedByDept)
            {
                Console.WriteLine($"\nDepartment:  {group.Key}");
                foreach (var emp in group)
                    Console.WriteLine(emp);
            }

            var projections = employees.Select(e => new { e.Name, e.Salary });

            Console.WriteLine("/n=== Names and Salaries ===");
            foreach (var item in projections)
                Console.WriteLine($"{item.Name} - {item.Salary:C}");

            employees.Add(new Employee(6, "Edwin", "Admin", 80000));

            Console.WriteLine("\nAdd a new staff: Edwin");
            var employeeToUpdate = employees.FirstOrDefault(e => e.Id == 2);
            if (employeeToUpdate != null)
            {
                employeeToUpdate.Salary = 70000;
                Console.WriteLine("\nUpdated Ifeanyi's salary to 300000");
            }
            Console.WriteLine("\n=== Update Employee List ===");
            foreach (var emp in employees)
                Console.WriteLine(emp);

            Console.WriteLine("\nPress any key to exit");
            Console.ReadKey();
        }

        class Employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Salary { get; set; }
            public string Department { get; set; }

            public Employee(int id, string name, string department, decimal salary)
            {
                Id = id;
                Name = name;
                Salary = salary;
                Department = department;
            }

            public override string ToString()
            {
                return $"{Id}:{Name} - {Department} - {Salary:C}";
            }
        }
    }
}
