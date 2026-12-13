namespace String_Example_Real_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System.Diagnostics.Tracing;

namespace String_Example_Real
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                string str = "C# is a object Oriented Programming language";

                // Console.WriteLine(str.ToLower());
                // Console.WriteLine(str.ToUpper());


                // Console.WriteLine(str.StartsWith("pro"));
                // Console.WriteLine(str.EndsWith("ing"));
                // Console.WriteLine(str.Contains("mmm"));




                //Console.WriteLine(str.Split(' '));
                //var arr = str.Split(' ');
                //foreach (var item in arr)
                //{
                //    Console.WriteLine(item);
                //}



                //Console.WriteLine(str.Substring(3,6));
                //Console.WriteLine(str.Replace("object ","function "));

                // Console.WriteLine(str.Insert(3,"Ram "));  // insert at pertcular index
                // Console.WriteLine(str.IndexOf('i'));




                //var result = str.Split(' ')
                //    .GroupBy(Word => Word);

                //foreach (var item in result)
                //{
                //    Console.WriteLine(item.Key +  " " + item.Count());
                //}





                string[] arr = str.Split(' ');
                foreach (string item in arr)
                {
                    int count = 1;

                    foreach (string word in arr)
                    {
                        if (word == item)
                        {
                            count++;
                        }
                    }
                    Console.WriteLine(item + "  " + count);
                }

                Console.WriteLine(str);


            }
        }
    }

}
    }
}
