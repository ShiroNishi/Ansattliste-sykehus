using System;
using System.Collections.Generic;
using System.Text;

namespace Ansattliste_sykehus
{
    internal class Employee
    {
        private string _name;
        private string _role;
        private string _department;
        private bool _isOnDuty;

        public Employee(string name, string role, string department, bool isOnDuty)
        {
            _name = name;
            _role = role;
            _department = department;
            _isOnDuty = isOnDuty;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Navn: {_name}"); //gjør på resten og
        }
    }
}
