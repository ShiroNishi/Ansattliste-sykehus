using System;
using System.Collections.Generic;
using System.Text;

namespace Ansattliste_sykehus
{
    internal class App
    {
        public EmployeeRegister register = new EmployeeRegister();
        public void Run()
        {
            while (true)
            {
                Console.WriteLine("Velkommen!");
                Console.WriteLine("Hva vil du gjøre?");
                Console.WriteLine("  1. Legg til Ansatt");
                Console.WriteLine("  2. Vis alle ansatte");
                Console.WriteLine("  3. Vis ansatte på vakt");
                Console.WriteLine("  4. Vis ansatte på avdeling");
                Console.WriteLine("  5. Avslutt");
                var choice = Console.ReadLine();
                if (choice == "5") System.Environment.Exit(0);
                else ChooseAction(choice);
            }
        }

        public void ChooseAction(string? choice)
        {
            var result = choice switch //endre til den andre switchen/if
            {
                "1" => "",
                "2" => register.ShowAllEmployees(),
                "3" => "test3",
                "4" => "test4",
                _ => "Feil",
            };
        }

        //meny i app
        //lage instanse av Employee med dataen/input i app
        //register.addemployee(emp emp) for å pushe


    }
}
