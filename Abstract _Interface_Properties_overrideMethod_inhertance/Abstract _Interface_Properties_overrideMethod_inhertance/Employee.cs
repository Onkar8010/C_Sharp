using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract__Interface_Properties_overrideMethod_inhertance
{
    public abstract class Employee : IEmplo     // abstract class // inherit interface in abstract parent class
    {

         public string Name { get; set; }    //property

        public int Age { get; set; }      //property




        public abstract void Display();   //abstract method at list one abstract method is required in abstract class








    }
}
