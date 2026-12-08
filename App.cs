using System;
using System.Collections.Generic;
using System.Text;

namespace Ansattliste_sykehus
{
    internal class App
    {

        public void Run()
        {
            Console.WriteLine("Velkommen!");
            Console.WriteLine("Hva vil du gjøre?");
            Console.WriteLine("  1. Legg til Ansatt");
            Console.WriteLine("  2. Vis alle ansatte");
            Console.WriteLine("  3. Vis ansatte på vakt");
            Console.WriteLine("  4. Vis ansatte på avdeling");
            Console.WriteLine("  5. Avslutt");
            var choice = Console.ReadLine();
            if (choice == "5") return;
            else ChooseAction(choice);
        }

        public void ChooseAction(string? choice)
        {
            var result = choice switch
            {
                "1" => AddEmployeeTemplate(),
                "2" => "test2",
                "3" => "test3",
                "4" => "test4",
                _ => "Feil",
            };
        }

        public Employee AddEmployeeTemplate()
        {

        }
    }
}
