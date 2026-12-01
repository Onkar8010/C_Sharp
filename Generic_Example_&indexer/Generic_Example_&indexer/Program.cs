namespace Generic_Example__indexer
{
    internal class Program
    {
        static void Main(string[] args)
        {

            MyList<string> obj1 = new MyList<string>();

            obj1[0] = "shendkar";
            obj1[1] = "Onkar";

            //Console.WriteLine(obj1[0]);
            //Console.WriteLine(obj1[1]);  // option Display Function
            obj1.Display();

            MyList<int> obj2 = new MyList<int>();
            obj2[0] = 10;
            obj2[1] = 20;

            //Console.WriteLine(obj2[0]);
            //Console.WriteLine(obj2[1]);  // option Display Function 
            obj2.Display();

        }
    }
}
