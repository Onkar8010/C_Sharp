using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_Class_Real
{
    public class calculater :AbstractCal, ICalculater
    {
        public override int Add(int a,int b)
        {
            return a + b;
        }
        public override int Sub(int a, int b)
        {
            return a - b;
        }

        public  int multiply(int a, int b)
        {
            return a * b;
        }


    }
}
