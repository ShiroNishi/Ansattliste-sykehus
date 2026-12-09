using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml.Serialization;

namespace Ansattliste_sykehus
{
    internal class App
    {
        public EmployeeRegister register = new EmployeeRegister();
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\nHva vil du gjøre?");
                Console.WriteLine("  1. Legg til ansatt");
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
            switch (choice)
            {
                case "1":
                    RegisterNewEmployee();
                    break;
                case "2":
                    register.ShowAllEmployees();
                    Console.WriteLine("\nTrykk på en tast for å gå tilbake til hovedmenyen");
                    Console.ReadKey();
                    break;
                case "3":
                    register.ShowEmployeesOnDuty();
                    Console.WriteLine("\nTrykk på en tast for å gå tilbake til hovedmenyen");
                    Console.ReadKey();
                    break;
                case "4":
                    Console.WriteLine("Skriv hvilken avdeling du vil se:");
                    var department = Console.ReadLine();
                    register.ShowEmployeesByDepartment(department);
                    Console.WriteLine("\nTrykk på en tast for å gå tilbake til hovedmenyen");
                    Console.ReadKey();
                    break;
                default:
                    break;
            }
        }

        public void RegisterNewEmployee()
        {
            string role = "";
            Console.WriteLine("\nSkriv navn på ny ansatt:");
            var name = Console.ReadLine();
            Console.WriteLine($"\nVelg rolle for {name}:");
            Console.WriteLine("  1. Lege");
            Console.WriteLine("  2. Sykepleier");
            var roleChoice = "";
            while (roleChoice == "")
            {
                roleChoice = Console.ReadLine(); //ReadKey??
                if (roleChoice == "1") role = "Lege";
                else if (roleChoice == "2") role = "Sykepleier";
                else
                {
                    Console.WriteLine("\nSkriv 1 eller 2");
                    roleChoice = "";
                }
            }
            Console.WriteLine($"\nSkriv hvilken avdeling {name} jobber på:");
            var department = Console.ReadLine();
            register.employees.Add(new Employee(name, role, department, false));
            Console.WriteLine($"\n{name} er registrert. Trykk på en tast for å gå " +
                $"tilbake til hovedmenyen.");
            Console.ReadKey();
        }

        //meny i app
        //lage instanse av Employee med dataen/input i app
        //register.addemployee(emp emp) for å pushe
    }
}
