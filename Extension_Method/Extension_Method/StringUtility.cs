using System;
using System.Collections.Generic;
using System.Text;

namespace Extension_Method
{
    public static  class StringUtility
    {

        public  static string ConvertToUpperCase(this string str)
        {
            return str.ToUpper();
        }
    }
}
