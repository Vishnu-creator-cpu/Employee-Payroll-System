using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePayroll
{
    abstract class Employee
    {
        // Common Attributes 
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public double BasicSalary { get; set; }

        // Constructor
        public Employee(int id, string name, double salary)
        {
            EmployeeId = id;
            EmployeeName = name;
            BasicSalary = salary;
        }

        // Abstract Method
        public abstract double CalculateSalary();

        // Common Method
        public void DisplayEmployeeDetails()
        {
            Console.WriteLine("Employee ID   : " + EmployeeId);
            Console.WriteLine("Employee Name : " + EmployeeName);
            Console.WriteLine("Basic Salary  : " + BasicSalary);
        }
    }
}
