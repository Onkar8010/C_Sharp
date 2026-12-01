using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace LInked_List_Example
{
    internal class LinkedList<T>
    {
        Node<T> Tail;

        public LinkedList()
        {
            Tail = default;
        }

        public void InsertFromBeginning(T data)
        {
            Node<T> ptr = new Node<T>();
            ptr.SetData(data);
            if (Tail == null)
            {
                Tail = ptr;
                Tail.SetNext(Tail);
                Tail.SetPrevious(Tail);
            }
            else
            {
                (Tail.GetNext()).SetPrevious(ptr);
                ptr.SetNext(Tail.GetNext());
                ptr.SetPrevious(Tail);
                Tail.SetNext(ptr);
            }
        }
        public void InsertFromEnd(T data)
        {
            Node<T> ptr = new Node<T>();
            ptr.SetData(data);
            if (Tail == null)
            {
                Tail = ptr;
                Tail.SetNext(Tail);
                Tail.SetPrevious(Tail);
            }
            else
            {
                ptr.SetNext(Tail.GetNext());
                ptr.SetPrevious(Tail);
                Tail.GetNext().SetPrevious(ptr);
                Tail.SetNext(ptr);
                Tail = ptr;
            }
        }
        public void DelteFromBeginning()
        {
            if (Tail == null)
            {
                Console.WriteLine("No node is Available!");
            }
            else
            {
                if (Tail == Tail.GetNext())
                {
                    Tail = null;
                }
                else
                {
                    Node<T> Temp = Tail.GetNext();
                    (Temp.GetNext()).SetPrevious(Tail);
                    Tail.SetNext(Temp.GetNext());
                    Temp = null;
                }
            }
        }
        public void DeleteFromEnd()
        {

            if (Tail == null)
            {
                Console.WriteLine("No Node is Available!");
            }
            else
            {
                if (Tail == Tail.GetNext())
                {
                    Tail = null;
                }
                else
                {

                    (Tail.GetPrevious()).SetNext(Tail.GetNext());
                    (Tail.GetNext()).SetPrevious(Tail.GetPrevious());
                    Node<T> temp = Tail.GetPrevious();
                    Tail = null;
                    Tail = temp;
                }
            }
        }
        //public void Display()
        //{
        //    if (Tail == null)
        //    {
        //        Console.WriteLine("No node is available !");
        //    }
        //    else
        //    {
        //        Node<T> Temp = Tail.GetNext();

        //        do
        //        {
        //            Console.WriteLine(Temp.GetData());
        //            Console.ReadLine();
        //            Temp = Temp.GetNext();
        //        } while (Temp != Tail.GetNext());

        //    }
        //}


        public override string ToString()
        {
            string str = "[";
            int count = 0;

            if (Tail == null)
            {
                return "[]";
            }

            Node<T> Temp = Tail.GetNext();

            do
            {
                if (count > 0)
                {
                    str = str + ", ";
                }

                str = str + Temp.GetData();

                count++;

                Temp = Temp.GetNext();

            } while (Temp != Tail.GetNext());

            str = str + "]";

            return str;
        }

    }


}using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace LInked_List_Example
{
    internal class LinkedList<T>
    {
        Node<T> Tail;

        public LinkedList()
        {
            Tail = default;
        }

        public void InsertFromBeginning(T data)
        {
            Node<T> ptr = new Node<T>();
            ptr.SetData(data);
            if (Tail == null)
            {
                Tail = ptr;
                Tail.SetNext(Tail);
                Tail.SetPrevious(Tail);
            }
            else
            {
                (Tail.GetNext()).SetPrevious(ptr);
                ptr.SetNext(Tail.GetNext());
                ptr.SetPrevious(Tail);
                Tail.SetNext(ptr);
            }
        }
        public void InsertFromEnd(T data)
        {
            Node<T> ptr = new Node<T>();
            ptr.SetData(data);
            if (Tail == null)
            {
                Tail = ptr;
                Tail.SetNext(Tail);
                Tail.SetPrevious(Tail);
            }
            else
            {
                ptr.SetNext(Tail.GetNext());
                ptr.SetPrevious(Tail);
                Tail.GetNext().SetPrevious(ptr);
                Tail.SetNext(ptr);
                Tail = ptr;
            }
        }
        public void DelteFromBeginning()
        {
            if (Tail == null)
            {
                Console.WriteLine("No node is Available!");
            }
            else
            {
                if (Tail == Tail.GetNext())
                {
                    Tail = null;
                }
                else
                {
                    Node<T> Temp = Tail.GetNext();
                    (Temp.GetNext()).SetPrevious(Tail);
                    Tail.SetNext(Temp.GetNext());
                    Temp = null;
                }
            }
        }
        public void DeleteFromEnd()
        {

            if (Tail == null)
            {
                Console.WriteLine("No Node is Available!");
            }
            else
            {
                if (Tail == Tail.GetNext())
                {
                    Tail = null;
                }
                else
                {

                    (Tail.GetPrevious()).SetNext(Tail.GetNext());
                    (Tail.GetNext()).SetPrevious(Tail.GetPrevious());
                    Node<T> temp = Tail.GetPrevious();
                    Tail = null;
                    Tail = temp;
                }
            }
        }
        //public void Display()
        //{
        //    if (Tail == null)
        //    {
        //        Console.WriteLine("No node is available !");
        //    }
        //    else
        //    {
        //        Node<T> Temp = Tail.GetNext();

        //        do
        //        {
        //            Console.WriteLine(Temp.GetData());
        //            Console.ReadLine();
        //            Temp = Temp.GetNext();
        //        } while (Temp != Tail.GetNext());

        //    }
        //}


        public override string ToString()
        {
            string str = "[";
            int count = 0;

            if (Tail == null)
            {
                return "[]";
            }

            Node<T> Temp = Tail.GetNext();

            do
            {
                if (count > 0)
                {
                    str = str + ", ";
                }

                str = str + Temp.GetData();

                count++;

                Temp = Temp.GetNext();

            } while (Temp != Tail.GetNext());

            str = str + "]";

            return str;
        }

    }


}