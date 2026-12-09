using System;
using System.Collections.Generic;
using System.Text;

namespace Ansattliste_sykehus
{
    internal class Employee
    {
        private string _name;
        private string _role;
        public string _department { get; private set; }
        public bool IsOnDuty;

        public Employee(string name, string role, string department, bool isOnDuty)
        {
            _name = name;
            _role = role;
            _department = department;
            IsOnDuty = isOnDuty;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"\nNavn: {_name}");
            Console.WriteLine($"Rolle: {_role}");
            Console.WriteLine($"Avdeling: {_department}");
            Console.WriteLine($"På jobb: {(IsOnDuty ? "Ja" : "Nei")}");        
        
        }

    }
}
