namespace LINQ_Exammple
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();
            employees.Add(new Employee()
            {

                EmployeeId = 1,
                Name = "Onkar",
                Age = 23,
                Email = "Onkar@gmail.com",
                Salary = 40000,
                Department="IT"



            });
            employees.Add(new Employee()
            {

                EmployeeId = 2,
                Name = "prasad",
                Age = 22,
                Email = "Prasad@gmail.com",
                Salary = 80000,
                Department = "IT"



            });


            employees.Add(new Employee()
            {

                EmployeeId = 3,
                Name = "Sushant",
                Age = 23,
                Email = "Sushant@gmail.com",
                Salary = 60000,
                Department = "Admin"



            });

            employees.Add(new Employee()
            {

                EmployeeId = 4,
                Name = "Krishana",
                Age = 23,
                Email = "Krishana@gmail.com",
                Salary = 70000,
                Department = "Admin"



            });
            //filter by salary

            //var filteredList = employees.Where((emp) => emp.Salary >= 50000).ToList();
            // Console.WriteLine(filteredList.Count);

            // foreach (var employee in filteredList)
            // {
            //     Console.WriteLine(employee);
            // }

            // order by salary and age //

            //var orderList = employees.OrderBy((emp) => emp.Salary)
            //     .ThenBy((emp) => emp.Age)
            //     .ToList();
            //foreach (var item in orderList)
            //{
            //    Console.WriteLine(item);
            //}


            //var orderList = employees.OrderByDescending((emp) => emp.Salary)
            //     .ThenByDescending((emp) => emp.Age)
            //     .ToList();
            //foreach (var item in orderList)
            //{
            //    Console.WriteLine(item);
            //}


            ///////// SELECTION ////////
            //  use annonumes function

            //var mapList=  employees.Select((emp) =>new { Name = emp.Name, Age = emp.Age , Salary = emp.Salary}) .ToList();

            //  foreach(var employeeName in mapList)
            //  {
            //      Console.WriteLine(employeeName);
            //  }

            // get First Employee


            //var e1=  employees.FirstOrDefault();
            //  Console.WriteLine(e1);



            //  // single or Default value 

            //var e1=  employees.SingleOrDefault((emp)=>emp.Salary == 50000);

            //  Console.WriteLine(e1);


            //1) first method
            //2) FirstOrDefault
            //3) Single
            //4) SingleOrDefault


            //var pageNumber = 1;
            //var pageSize = 2;
            //var start = (pageNumber - 1) * pageSize;

            //var page1Employees = employees.Skip(start).Take(pageSize).ToList();

            //foreach (var item in page1Employees)

            //{

            //    Console.WriteLine(item);
            //}


            //third highest salary of employee
            //var thirdHighestSalary =  employees.OrderByDescending((emp)=>emp.Salary)
            //      .Skip(2)
            //      .FirstOrDefault();
            //  Console.WriteLine(thirdHighestSalary);


            // lowest salary
            //var lowestSalary=  employees.OrderByDescending((emp)=>emp.Salary).Skip(3).FirstOrDefault();
            //Console.WriteLine(lowestSalary);





            // // group by

            //var GroupList= employees.GroupBy((emp) => emp.Department)
            //     .Select((g) => new
            //     {
            //         Deprtment = g.Key,
            //         Names = g.Select((e) => e.Name).ToList()
            //     })
            //     .ToList();

            // foreach(var employee in GroupList)
            // {
            //     Console.WriteLine(employee);
            // }






            // select many
            var GroupList = employees.GroupBy((emp) => emp.Department)
                 .Select((g) => new
                 {
                     Deprtment = g.Key,
                     Names = g.Select((e) => e.Name).ToList()
                 })
                 .SelectMany((a)=> a.Names)
                 .ToList();

            foreach (var employee in GroupList)
            {
                Console.WriteLine(employee);
            }

        }
    }
}
