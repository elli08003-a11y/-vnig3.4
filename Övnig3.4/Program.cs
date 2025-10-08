using System;
namespace Övning3_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många hela minuter är din låt");
            int x = int.Parse(Console.ReadLine());
            switch (x)
            {
                case 2:
                    Console.WriteLine("Hur många extra secunder är din låt");
                    int y = int.Parse(Console.ReadLine());
                    if (y >= 45 && y <= 59)
                        Console.WriteLine("Din låt får vara med");
                    else
                        Console.WriteLine("Den är för kort");
                    break;
                case 3:
                    Console.WriteLine("Din låt får vara med");
                    break;
                case 4:
                    Console.WriteLine("Hur många exstra secunder är din låt.");
                    int z = int.Parse(Console.ReadLine());
                    if (z <= 20)
                        Console.WriteLine("Din lår kan vara med");
                    else
                        Console.WriteLine("Din låt får inte vara med");
                    break;
            }
        }
    }
}