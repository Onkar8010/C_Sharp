using System;
using System.Collections.Generic;
using System.Text;

namespace Array1_String
{
    public class Person : IComparable<Person>
    {
        
        public string Name { get; set; }

        public int Age { get; set; }


        

        public int CompareTo(Person other)
        {
            if ( this.Age >other.Age)
            {
                return 1;
            }
            else if (this.Age < other.Age)
            {
                return -1;
            }
            else
            {
                return 0;
            }
        }
     }
}
