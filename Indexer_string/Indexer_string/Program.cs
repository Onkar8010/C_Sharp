namespace Indexer_string
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyList obj = new MyList();

            obj[0] = "Onkar";
            obj[1] = "sushant";
            obj[2] = "sachin";


            Console.WriteLine(obj[0]);
            Console.WriteLine(obj[1]);
            Console.WriteLine(obj[2]);

        }
    }
}
