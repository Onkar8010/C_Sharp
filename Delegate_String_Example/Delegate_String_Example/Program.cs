using System.Security.Cryptography.X509Certificates;

namespace Delegate_String_Example
{
    public class Program
    {
        public delegate void MyDelegate(string name);
        static void Main(string[] args)
        {
            Student student = new Student();

            MyDelegate del = student.Display;

            del("onkar");
         
           
        }
    }
}
