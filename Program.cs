using System.Diagnostics.Metrics;

namespace EmployeePayroll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new Developer(101, "Vishnu", 40000, 5000);
            Employee emp2 = new Manager(102, "Rajesh", 60000, 15000);
            Employee emp3 = new Tester(103, "Siva", 35000, 3000);

            Employee[] employees = { emp1, emp2, emp3 };

            foreach (Employee emp in employees)
            {
                emp.DisplayEmployeeDetails();
                Console.WriteLine("Net Salary : " +
                                  emp.CalculateSalary()); 
            }

            Console.ReadLine();
        }
    }
}
