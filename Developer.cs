using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePayroll
{
    class Developer : Employee
    {
        public double ProjectAllowance { get; set; }

        public Developer(int id, string name, double salary,
                         double allowance)
            : base(id, name, salary)   // Constructor Chaining
        {
            ProjectAllowance = allowance;
        }

        public override double CalculateSalary()
        {
            return BasicSalary + ProjectAllowance;
        }
    }
}
