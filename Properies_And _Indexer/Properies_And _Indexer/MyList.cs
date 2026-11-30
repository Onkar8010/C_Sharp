using System;
using System.Collections.Generic;
using System.Text;

namespace Properies_And__Indexer
{
    public class MyList   //indexer <T> where  T = Person 
    {
        private int[] arr;

        public MyList()
        {
            arr =new int[10];
        }



        public int this[int idx]
        {
            get
            {
                if (idx >= 0 && idx < 10)
                {
                    return arr[idx];
                }
                else
                {
                    Console.WriteLine("you are out of index.");
                    return -1; // Or some default value
                }

            }
            set
            {
                if(idx>=0 && idx <10)
                {
                    arr[idx] = value;
                }
                else
                {
                    Console.WriteLine("you are out of index.");
                }
                
            }
        
        }

        public override string ToString()
        {
            string str = "[";
            int count = 0;
            foreach (int i in arr)
            {
                count++;
                if (count == 10)
                {
                    str = str += i + "]";

                }
                else
                {
                    str = str += i + ",";

                }

            }

            return str;
           // return $"[{arr[0]},{arr[1]},{arr[2]},{arr[3]}]";
        }

    }
}
