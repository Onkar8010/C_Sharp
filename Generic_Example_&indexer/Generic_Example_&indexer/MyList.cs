using System;
using System.Collections.Generic;
using System.Text;

namespace Generic_Example__indexer
{
    public class MyList<T>
    {
        private T[] arr = new T[5];
        private int count = 0;
        
        public T this [int idx]

        {
            get
            {
                return arr[idx];
            }
            set
            {
                arr[idx] = value;
                count++;
            }
        }

        public void Display()
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(arr[i]);
            }
        }
    }
}
