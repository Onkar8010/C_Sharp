using System;
using System.Collections.Generic;
using System.Text;

namespace LINQ_Exammple
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }

        public int Age { get; set; }

        public string Email { get; set; }
        public double Salary { get; set; }
        public string Department { get; set; }

        public override string? ToString()
        {
            return $"""

                Employee(
                 EmployeeId ={EmployeeId},
                 Name ={Name},
                 Age ={Age},
                 Email ={Email},
                 Salary ={Salary}
                 Dapartment = {Department}

                
                )
                """;
        }
    }
}
