namespace Example_Of__Ref_Keyword
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            emp.Salary = 20000;
            Console.WriteLine("Before " +emp.Salary);
            UpdateSalary(ref emp);
            Console.WriteLine("After "+ emp.Salary);




            static void UpdateSalary(ref Employee e)
            {

                e.Salary = 30000;
            }

        }
    }
}
