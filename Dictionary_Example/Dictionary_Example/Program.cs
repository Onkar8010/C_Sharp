namespace Dictionary_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int,string >d1 =new Dictionary<int, string>();



            //d1.Add(1, "onkar");

            d1[1] ="onkar";
            d1[2] = "seeta";
            d1[3] = "geeta";
            d1[4] = "prasad";

            // d1.Remove(1);

            // Console.WriteLine(d1[2]); // accessing value using key and indexer


            //d1.Keys.ToList().ForEach((key) => Console.WriteLine(key));
            //d1.Values.ToList().ForEach((key) => Console.WriteLine(key));


            //  Console.WriteLine(d1.ContainsKey(1)); // value is present or not

            //foreach (var item in d1)
            //{
            //    Console.WriteLine(item.Key + " " +item.Value);

            //}

         var d2 = d1.Where((pair) => pair.Value.Contains("e")).ToDictionary();

            foreach (var item in d2)
            {
                Console.WriteLine(item.Key + " " + item.Value);
            }

        }
    }
}
