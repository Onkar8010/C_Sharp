namespace CA___Lists
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> l1 = new List<int>();// create lists
            l1.Add(10);
            l1.Add(20);
            l1.Add(30);
            l1.Add(40);
            l1.Add(70);
            l1.Add(60);
            l1.Add(40);
            l1.Add(80); ;
            l1.Add(90);
            l1.Add(10);

            //l1.Remove(10);
            //l1.RemoveAll((num) => num == 50); // use arro function to remove all elements that are equal to 50 use predicate delegate

            // l1.RemoveAt(3);

            // update element at index 0
            // l1[0] = 100;

            //  Console.WriteLine(l1[0]);

            // insert element at index 3
            // l1.Insert(3, 200);

            // clear all elements from the list

            // l1.Clear();

            //  Console.WriteLine(l1.IndexOf(70));// return the index of the first occurrence of 70

            //sort the list in ascending order
            // l1.Sort();

            // reverse the list
            // l1.Reverse();





            //Console.WriteLine(l1.Count);
            //Console.WriteLine(l1.Capacity);


           var l2 = l1.Where((num) => num > 50).ToList();   // where method always return IEnumerable so we need to convert it to list using ToList method






            //Console.WriteLine(l1.Count);
            //Console.WriteLine(l1.Capacity);
            //
            //
            //
            //first method  forEach loop


            // 
            //foreach (int num in l2)
            //{
            //    Console.WriteLine(num);
            //}

            var l3 = l1.Select((num) => num * num).ToList(); // select method always return IEnumerable so we need to convert it to list using ToList method

            l3.ForEach((num)=> Console.WriteLine(num)); // iEnumerable forEach loop to print all elements in the list

            

        }
    }
}
