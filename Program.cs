using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingFirstProject
{
    internal class Program
    {
        static void Main()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;

            int health = 100;

            Console.WriteLine("My health is:");
            Console.WriteLine(health);
            Console.WriteLine("press a button");
            Console.ReadKey();
            Console.Clear();

            //whabam! I got hit by an attack
            health = health - 20;
            Console.WriteLine("Ouch, you got hit by an attack");
            Console.WriteLine("My health is:");
            Console.WriteLine(health);
            Console.ReadKey();


        }
    }
}
