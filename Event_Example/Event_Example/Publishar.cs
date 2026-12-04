using System;
using System.Collections.Generic;
using System.Text;

namespace Event_Example
{
    public delegate void MyDelegate();
    public class Publishar
    {
        private MyDelegate myDelegate;

        public event MyDelegate MyEvent

        {
            add
            {
                myDelegate += value;
            }
            remove
            {
                myDelegate -= value;
            }
        }

        private void RaiseEvent()
        {
            if (myDelegate != null)
            {
                Console.WriteLine("Event is raised");
                myDelegate();
            
            }
        }
        public void UploadVideo()
        {

            Console.WriteLine("Video Uploaded Successfully");
            RaiseEvent();
        
        }


    }
}
