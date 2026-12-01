using System;
using System.Collections.Generic;
using System.Text;

namespace Indexer_simple
{
    public class MyList
    {
        private int[] arr = new int[5];

        public int this[int idx]
        {
            get
            {
                return arr[idx];

            }
            set
            {
                arr[idx] = value;
            }

        }





    }
}
