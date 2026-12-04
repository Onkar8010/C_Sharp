using System.ComponentModel.DataAnnotations;

namespace Event_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Publishar publishar = new Publishar();
            Subscriber subscriber1 = new Subscriber()

            { 
            
             Email ="Onkar@gmail.com"
            
            };


            Subscriber subscriber2 = new Subscriber()

            {

                Email ="Abc@gmail.com"
            
            };

            publishar.MyEvent += subscriber1.EventHandler;
            publishar.MyEvent += subscriber2.EventHandler;
            publishar.UploadVideo();
        } 
    }
}
