using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class Developer : Employee
    {
        public Developer(string name, int salary)
        {
            Name = name;
            Salary = salary;
        }

        public void WriteCode()
        {
            Console.WriteLine($"{Name} is writing code");
        }
    }
}
