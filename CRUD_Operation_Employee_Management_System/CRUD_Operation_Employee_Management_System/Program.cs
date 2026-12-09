using System.Threading.Channels;

namespace CRUD_Operation_Employee_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeManager obj = new EmployeeManager();

            int choice;

            do
            {
                var menu = """

                    1 ->Add Employee
                    2-> get all Employee
                    3-> Get EmployeeById
                    4-> Delete employee
                    5-> update Employee
                    6-> Exit




                    """;
                Console.WriteLine(menu);
                chioce = Convert.ToInt32(Console.WriteLine());

                switch (choice)
                {

                    case 1: EmployeeManager.
                
                
                }



            } while (choice != 6);
        }
    }
}
