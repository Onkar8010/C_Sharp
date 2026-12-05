namespace Abstract__Interface_Properties_overrideMethod_inhertance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ChildEmployee emp = new ChildEmployee();

            emp.Name = "onkar";
            emp.Age = 25;
            emp.Salary = 25000;


            emp.Work();   // call override method from child class
            emp.Display(); // call interface method from parent class
        }
    }
}
