using System;

namespace Session1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Hello World!");

            Console.WriteLine("what is your name ?");
           string firstName = Console.ReadLine();
            Console.WriteLine("Your name is " + firstName);
            
            Console.WriteLine("what is your lastName ?");
            string lastName = Console.ReadLine();
            Console.WriteLine("Your lastName is " + lastName);


            Console.WriteLine("what is your Nationalno ?");
            string nationalno = Console.ReadLine();
            Console.WriteLine("Your Nationalno is " + nationalno);

            Console.WriteLine("what is your AccountCode ?");
            string accountCode = Console.ReadLine();
            Console.WriteLine("Your AccountCode is " + accountCode);



        }
    }
}
