
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagementSystem
{
    public class EmployeeManager
    {
        private Dictionary<int, Employee> employees;
        private int employeeCount = 0;

        public EmployeeManager()
        {
            employees = new Dictionary<int, Employee>();
        }

        public string AddEmployee()
        {
            Console.Write("Enter name of the employee: ");
            var name = Console.ReadLine();

            Console.Write("Enter age of the employee: ");
            var age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter email of the employee: ");
            var email = Console.ReadLine();

            Console.Write("Enter salary of the employee: ");
            var salary = Convert.ToDecimal(Console.ReadLine());

            var employeeId = ++employeeCount;

            var newEmployee = new Employee()
            {
                employeeId = employeeId,
                name = name,
                age = age,
                email = email,
                salary = salary
            };

            employees.Add(employeeId, newEmployee);

            return "Employee is added successfully";
        }

        public List<Employee> GetEmployees()
        {
            return employees.Values.ToList();
        }

        public Employee GetEmployeeById()
        {
            Console.WriteLine("Enter the employee to get employee: ");
            var employeeId = Convert.ToInt32(Console.ReadLine());

            if (employees.ContainsKey(employeeId))
            {
                return employees[employeeId];
            }
            else
            {
                return null;
            }
        }

        public void DeleteEmployee()
        {
            Console.WriteLine("Enter the employee to get employee: ");
            var employeeid = Convert.ToInt32(Console.ReadLine());

            if (employees.ContainsKey(employeeid))
            {
                employees.Remove(employeeid);

                Console.WriteLine(
                    $"Employee with ID {employeeid} deleted successfully"
                );
            }
            else
            {
                Console.WriteLine(
                    $"Employee with ID {employeeid} is not present"
                );
            }
        }

        public void UpdateEmployee()
        {
            Console.WriteLine("Enter the employee to get employee: ");
            var employeeId = Convert.ToInt32(Console.ReadLine());

            if (employees.ContainsKey(employeeId))
            {
                var employee = employees[employeeId];

                Console.Write(
                    $"Current Name: {employee.name}. Enter name of the employee: "
                );
                var name = Console.ReadLine();

                Console.Write(
                    $"Current Age: {employee.age}. Enter age of the employee: "
                );
                var age = Convert.ToInt32(Console.ReadLine());

                Console.Write(
                    $"Current Email: {employee.email}. Enter email of the employee: "
                );
                var email = Console.ReadLine();

                Console.Write(
                    $"Current Salary: {employee.salary}. Enter salary of the employee: "
                );
                var salary = Convert.ToDecimal(Console.ReadLine());

                employee.name = name;
                employee.age = age;
                employee.email = email;
                employee.salary = salary;

                Console.WriteLine("Employee updated successfully");
            }
            else
            {
                Console.WriteLine("Employee not found!");
            }
        }
    }
}
