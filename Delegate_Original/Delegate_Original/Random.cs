using System;
using System.Collections.Generic;
using System.Text;

namespace Delegate_Original // two type of delegate  1 ) single class delegate  2) multi class delegate
{
    public class Random
    {

        public static bool IsEven(int num)
        { 

            return (num % 2 == 0);
        }

        public static bool IsOdd(int num)
        {

            return (num % 2 != 0);
        }
        


    }
}
