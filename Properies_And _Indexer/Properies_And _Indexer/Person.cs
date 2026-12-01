using System;
using System.Collections.Generic;
using System.Text;

namespace Properies_And__Indexer
{
    public class Person 
    {
        private string name;

        private int age;



        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }

        }

        public int Age{
            get
            {
                return age;
            }
            set
            {
                if (value >= 0 && value <= 125)
                {
                    age = value;
                }
                else
                {
                    Console.WriteLine( " Age Must Be between 0 and 125.");
                }
            } 
        }

        public override bool Equals(object? obj)
        {
            return obj is Person person &&
                   name == person.name &&
                   age == person.age;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(name, age);
        }

        public override string? ToString()
        {
            return $"person(Name: {Name}, Age: {Age})";
        }


    }
}
