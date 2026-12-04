using System;
using System.Collections.Generic;
using System.Text;

namespace Event_Example
{
    public class Subscriber
    {

         public string Email { get; set; }
        public void EventHandler()
        {

            Console.WriteLine($"Email is send to {Email}");
        }

    }
}
