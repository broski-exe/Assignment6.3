using Microsoft.VisualBasic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment6._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //My queue 
            Console.WriteLine("The customers in queue:\n");

            //customers that are queued
            Q myq = new Q();

            myq.Enqueue("Caesar", "619-728-4792");
            myq.Enqueue("Angelina", "547-958-7900");
            myq.Enqueue("Robert", "619-673-1212"); 
            myq.Enqueue("Frank", "904-953-0707");

            //show my quweue
            myq.Display();

            Console.WriteLine("\n------------");


           while (!myq.IsEmpty()) // while my queue is not empty
            {
                Console.WriteLine("Next customer:"); // print out next customer statement
                Console.WriteLine("------------");
                string helped = myq.Dequeue();/// make my string a customer called "helped"
                
                Console.WriteLine(helped);// print the number of the next person to be helped
                Console.WriteLine("------------");
                Console.WriteLine($"\n We have now helped customer with number {helped}.\n"); // print statement

                Console.WriteLine("Customers left:\n");
                myq.Display();//show who is next in queue...
                Console.WriteLine("\n");
            }        
           
        }
    }
}

   

