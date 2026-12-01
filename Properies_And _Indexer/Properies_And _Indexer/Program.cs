namespace Properies_And__Indexer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    Person p1 = new Person()
            //    {
            //        Name = "Onkar",
            //        Age = 25
            //    };
            //    p1.Name = "onkar";
            //    p1.Age = 25;

            //    Console.WriteLine(p1);

            //MyList list = new MyList();

            //    list[0] = 10;
            //    list[1] = 20;
            //    list[2] = 30;
            //    list[3] = 40;
            //Console.WriteLine(list);



            Person p1 = new Person()
            {
               Name = "Onkar",

                Age = 25

            };
            Person p2 = new Person() 
            { 
                Name = "Rohit",
                Age = 30
            };
            Console.WriteLine(p1 == p2);
            Console.WriteLine(p1.Equals(p2));





        }
    }
}
