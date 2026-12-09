using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem
{
    public class Employee
    {
        public int employeeId {  get; set; }
        public string name { get; set; }
        public int age { get; set; }
        public string email { get; set; }
        public decimal salary { get; set; }

        public override string ToString()
        {
            return $@"
        Employee Details
        EmployeeId : {employeeId}
        Name       : {name}
        Age        : {age}
        Email      : {email}
        Salary     : {salary}
    ";
        }
    }
}
