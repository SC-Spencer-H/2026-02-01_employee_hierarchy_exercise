using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class Manager : Employee
    {
        public Manager(string name, int salary)
        {
            Name = name;
            Salary = salary;
        }

        public void ApproveBudget()
        {
            Console.WriteLine("Budget approved");
        }
    }
}
