using System;

namespace EmployeeManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeManager manager = new EmployeeManager();

            while (true)
            {
                Console.WriteLine("\n=================================");
                Console.WriteLine("   EMPLOYEE MANAGEMENT SYSTEM");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. View All Employees");
                Console.WriteLine("3. Search Employee By ID");
                Console.WriteLine("4. Update Employee");
                Console.WriteLine("5. Delete Employee");
                Console.WriteLine("6. Exit");
                Console.WriteLine("=================================");

                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine(manager.AddEmployee());
                        break;

                    case 2:
                        var employees = manager.GetEmployees();

                        if (employees.Count > 0)
                        {
                            foreach (var emp in employees)
                            {
                                Console.WriteLine(emp);
                            }
                        }
                        else
                        {
                            Console.WriteLine("No employees found!");
                        }
                        break;

                    case 3:
                        var employee = manager.GetEmployeeById();

                        if (employee != null)
                        {
                            Console.WriteLine(employee);
                        }
                        else
                        {
                            Console.WriteLine("Employee not found!");
                        }
                        break;

                    case 4:
                        manager.UpdateEmployee();
                        break;

                    case 5:
                        manager.DeleteEmployee();
                        break;

                    case 6:
                        Console.WriteLine("Thank you for using Employee Management System!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }
            }
        }
    }
}