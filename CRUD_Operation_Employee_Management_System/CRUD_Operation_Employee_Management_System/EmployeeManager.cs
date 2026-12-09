using System;
using System.Collections.Generic;
using System.Text;

namespace CRUD_Operation_Employee_Management_System
{
    internal class EmployeeManager
    {

        private Dictionary<int, Employee> employees;
        private int employeeCount;

        EmployeeManager()
        { 
             employees= new Dictionary<int, Employee>();
            employeeCount = 0;


        }



       public void AddEmployee()
        {
            Console.WriteLine("Enter name of Employee");
            var name = Console.ReadLine();

            Console.WriteLine("Enter age of Employee");
            var age = Convert.ToInt32 (Console.ReadLine());


            Console.WriteLine("Enter email of Employee");
            var email = Console.ReadLine();

            Console.WriteLine("Enter salary of Employee");
            var Salary = Convert.ToDouble(Console.ReadLine());

            var employeeId = ++employeeCount;

            var newEmployee = new Employee()
            { 
                EmployeeId = employeeId,
                Name = name,
                Age = age,
                Email = email,
                Salary = Salary


            };
            employees.Add(employeeId ,newEmployee);
            Console.WriteLine($"Employee added successfully.Employee:{employeeId}");

        }


        public List<Employee> GetEmployees()
        {
            return employees.Values.ToList();
        }



        public Employee GetEmployeeById()
        {
            Console.WriteLine("Enter the employee id to get employee");
            var employeeId = Convert.ToInt32(Console.ReadLine());


            if (employees.ContainsKey(employeeId))
            {
                return employees[employeeId];
            }
            else {

                Console.WriteLine($"Employee With id {employeeId} is not present");
                return null;
            
            }

        }


        public void DeleteEmployee()
        {
            Console.WriteLine("Enter the employee id to delete employee");
            var employeeId = Convert.ToInt32(Console.ReadLine());

            if (employees.ContainsKey(employeeId))
            {
                employees.Remove(employeeId);
                Console.WriteLine($"Employee with id {employeeId} deleted successfully.");
            }
            else
            {
                Console.WriteLine($"Employee with id {employeeId} not found.");
            }
        }
        public void Updateemployee()
        {
            Console.WriteLine("Enter the employee id to delete employee");
            var employeeId = Convert.ToInt32(Console.ReadLine());

            if(employees.ContainsKey(employeeId))
            {
                var employee = employees[employeeId];
            }
            else
            {
                Console.WriteLine($"previous name {} Enter the new name of Employee");
                var name = Console.ReadLine();

                Console.WriteLine("Enter age of Employee");
                var age = Convert.ToInt32(Console.ReadLine());


                Console.WriteLine("Enter email of Employee");
                var email = Console.ReadLine();

                Console.WriteLine("Enter salary of Employee");
                var Salary = Convert.ToDouble(Console.ReadLine());
            }



        }


    }
}
