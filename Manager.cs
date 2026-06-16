using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePayroll
{
    class Manager : Employee
    {
        public double Bonus { get; set; }

        public Manager(int id, string name, double salary,
                       double bonus)
            : base(id, name, salary)
        {
            Bonus = bonus;
        }

        public override double CalculateSalary()
        {
            return BasicSalary + Bonus;
        }
    }
}
