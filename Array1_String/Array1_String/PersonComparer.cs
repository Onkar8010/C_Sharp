using System;
using System.Collections.Generic;
using System.Text;

namespace Array1_String
{
    internal class PersonComparer:IComparer<Person>
    {
        public int Compare(Person x, Person y)
        {
            if (x.Age > y.Age)
            {
                return 1;
            }
            else if (x.Age <y.Age)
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
