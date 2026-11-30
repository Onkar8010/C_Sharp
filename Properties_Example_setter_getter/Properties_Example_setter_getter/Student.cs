using System;
using System.Collections.Generic;
using System.Text;

namespace Properties_Example_setter_getter
{
    public class Student
    {
        private string name;

        public string Name
        
        {
            get
            {
                return name;
            }

            set
            {
                if (value.Length > 15)
                {
                    Console.WriteLine("name is too long");
                }
                else
                {
                    name = value;
                }
                
            }
                    
                
        
        }
    }
}
