namespace CA11Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter size of array");
            int size =Convert.ToInt32 (Console.ReadLine());

            int[] arr = new int[size];

            for(int i=0; i < size;i++)
            {
                Console.WriteLine($"Enter Value for index {i}");
                arr[i]= Convert.ToInt32(Console.ReadLine());
            }


            //int largest = arr[0];
            //foreach(int num in arr)
            //{
            //    if(largest < num)
            //    {
            //        largest = num;
            //    }
            //}
            //Console.WriteLine($"Largest Element is {largest}");






            //MaxNumberFromArray(arr);
            //MinNumberFromArray(arr);
            //Console.WriteLine(arr.IndexOf(20));
            arr.Sort();
            

            Console.WriteLine("array element are");

            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }

        }

        public static int MaxNumberFromArray(int[] arr)
        {
            int largest = arr[0];
            foreach (int num in arr)
            {
                if (largest < num)
                {
                    largest = num;
                }
            }
            Console.WriteLine($"Largest Element is {largest}");
            return largest;

        }




        public static int MinNumberFromArray(int[] arr)
        {
            int min = arr[0];
            foreach (int num in arr)
            {
                if (min > num)
                {
                    min = num;
                }
            }
            Console.WriteLine($"minimum Element is {min}");
            return min;

        }
    }
}
