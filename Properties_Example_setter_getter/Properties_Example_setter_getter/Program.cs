namespace Properties_Example_setter_getter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student();
            s.Name="onkar shendkar;";

            Console.WriteLine(s.Name);

            s.Name = "onkar";
            Console.WriteLine(s.Name);

        }
    }
}
