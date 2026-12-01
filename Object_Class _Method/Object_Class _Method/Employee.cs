using System;
using System.Collections.Generic;
using System.Text;

namespace Object_Class__Method
{
    public class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Employee employee && // Check if the object is of type Employee (is ) is operator
                   Name == employee.Name &&
                   Age == employee.Age;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Age);
        }
    }
}
