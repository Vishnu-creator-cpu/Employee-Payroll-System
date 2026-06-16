using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePayroll
{
    class Tester : Employee
    {
        public double Incentive { get; set; }

        public Tester(int id, string name, double salary,
                      double incentive)
            : base(id, name, salary)
        {
            Incentive = incentive;
        }

        public override double CalculateSalary()
        {
            return BasicSalary + Incentive;
        }
    }
}
