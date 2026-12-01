namespace Indexer_simple
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyList obj = new MyList();

            obj[0] = 10;
            obj[1] = 20;
            obj[3] = 30;



            Console.WriteLine(obj[0]);
            Console.WriteLine(obj[1]);
            Console.WriteLine(obj[3]);
        }
    }
}
