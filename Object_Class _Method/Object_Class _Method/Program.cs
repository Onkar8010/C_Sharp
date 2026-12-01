namespace Object_Class__Method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e1 = new Employee()
            {
                 Name ="onkar",
                 Age = 30
            };
            Employee e2 = new Employee()
            {
                Name = "onkar",
                Age = 30
            };
             Console.WriteLine(e1.Equals(e2)); // Output: True

        }
    }
}
