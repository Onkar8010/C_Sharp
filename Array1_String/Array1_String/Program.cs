namespace Array1_String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    string[] arr = ["onkar", "sushant", "prasad"];
            //    arr.Sort();
            //    Console.WriteLine("array element are");
            //    foreach(string  item in arr)
            //    {
            //        Console.WriteLine(item);
            //    }

            Person[] person = [

              new Person()
                {
                    Name ="onkar",
                    Age=24
                },

                 new Person()
                {
                    Name ="siddharth",
                    Age=26
                },

                 new Person()
                {
                    Name ="sidd",
                    Age=25
                }


              ];
            Array.Sort(person,new PersonComparer());
            foreach (Person persons in person)
            {
                Console.WriteLine(persons.Name);
            }


        }
    }
}
