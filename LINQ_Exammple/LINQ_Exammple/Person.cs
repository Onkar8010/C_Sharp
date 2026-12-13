using System;
using System.Collections.Generic;
using System.Text;

namespace LINQ_Exammple
{
    internal class Person
    {

        public string Name { get; set; }
        public int Age { get; set; }

        public override string? ToString()
        {
            return $"""

                Person(
                
                 Name ={Name},
                 Age ={Age}
                

                
                )
                """;


        }
    }
}
