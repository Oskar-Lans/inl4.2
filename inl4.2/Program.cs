using System;

namespace in42
{
    class Program
    {
        static void Main(string[] args)
        {
            
            int time = 0;
            int störst = 0;
            int heltal = 0;
            Console.WriteLine("om du inte vill skriva in ett till heltal, skriv då in ett udda tal");
            do
            {
                Console.WriteLine("Skriv in ett heltal");
                heltal = Int32.Parse(Console.ReadLine());
                if(heltal % 2 == 0)
                {
                        if (störst < heltal)
                        {
                            störst = heltal;
                        }
                }
               

                time++;
            }
            while (heltal %2 == 0);
            Console.WriteLine($"Det största heltalet var {störst}");
        }
    }
}