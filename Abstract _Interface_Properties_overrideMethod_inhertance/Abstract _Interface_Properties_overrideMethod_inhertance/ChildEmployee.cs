using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract__Interface_Properties_overrideMethod_inhertance
{
    public class ChildEmployee : Employee
    {
        public override double Salary { get; set; }   //override abstract property from parent class



        public override void Work()                 // override abstract method from parent class
        {
            Console.WriteLine("Child employee is working");
        }
    }
}
