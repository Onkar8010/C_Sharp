using System.Security.Cryptography.X509Certificates;

namespace Collection__Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter size of Array");
            int size = Convert.ToInt32(Console.ReadLine());

            int[] arr = new int[size];

            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Enter value for index  {i}");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }







            arr.Sort();
            MaxNumberFromArray(arr);
           MinNumberFromArray(arr);

            Console.WriteLine("Array Element are");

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

            int minimum = arr[0];
            foreach (int num in arr)

            {
                if (minimum > num)
                {
                    minimum = num;
                
                }
            }

            Console.WriteLine($"minimum number from array{minimum}");
            return minimum;



        }


    }
}
