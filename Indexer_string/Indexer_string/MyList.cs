using System;
using System.Collections.Generic;
using System.Text;

namespace Indexer_string
{
    public class MyList
    {

        private string[] arr = new string[5];




        public string this[int idx]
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
