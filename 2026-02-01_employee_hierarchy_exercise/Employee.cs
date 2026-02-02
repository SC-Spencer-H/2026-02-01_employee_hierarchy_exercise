using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class Employee
    {
        protected string Name { get; set; }
        protected int Salary { get; set; }

        public string GetName()
        {
            return Name;
        }
    }
}
