using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6._3
{
    internal class Node
    {
        public string name;
        public string data; //declaration of data to pass to my node
        public Node next; // declaration of next node to which i will link my node.

        public Node(string name,string data) // constructor of my node class
        {
            this.name = name;
            this.data = data; // this.data contains string val
            this.next = null; // this. next is null to start off
        }
    }

    class Q// implementation of a Queue data structure
        {
            Node front;// head
            Node rear;//tail

            int size;// size of the queue
            public Q()
            {
                front = rear = null; // nothing in queue when instantiated
                size = 0; // nothing loaded in a queue
            }

            public bool IsEmpty() // check if my queue is empty
            {
                return size == 0; // the size of my queue will be zero if it is empty
            }

            //Addlast O(1)

            public void Enqueue(string name,string number) // enqueue takes value
            {
            
                Node newNode = new Node(name,number);

                if (IsEmpty())
                {
                    front = newNode;// first in the q
                    rear = newNode;// also refers to the same node... first and last
                }
                else
                {
                    rear.next = newNode;// if its not the first in thr q.. the rear of the queuue is another node..
                    rear = newNode;// assings the last node as the last in q...(dont confuse this!.)
                }
                size++; //incerased size of the queue
            }

            // removefirst O(1)
            public string Dequeue()
            {
                if (IsEmpty()) // if the q is empty there is nothing to dequeue
                {
                    throw new InvalidOperationException("Queue is empty");

                }
                string name = front.name;
                string number = front.data;// the first item to dequeue will always be in the front of a classic queue
                front = front.next;// the next item in the queue is now assigned the front of the queue
                size--; // decrease size as the queue shrinks
                if (IsEmpty())// once the q is empty 
                {
                    rear = null;// the rear should now be null once we have run out...
                }
                return number;// give the value that is deqeueud
            }
            public void Display()
            {
                Node temp = front; // temp value?? how come?? this temp to display changes??
                if (IsEmpty())
                {
                    Console.WriteLine("All customers have been helped!");// if nothing to display..show this
                    return;
                }
                while (temp != null)
                {
                    Console.Write($"Customer: {temp.name} -- {temp.data}\n");// front data will be displayed
                    temp = temp.next;// and then loop again to show the next data entry...now i see why its temp... its dynamic..
                }
            }


        }

    
}

