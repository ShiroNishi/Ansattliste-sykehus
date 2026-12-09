using System;
using System.Collections.Generic;
using System.Text;

namespace Ansattliste_sykehus
{
    internal class EmployeeRegister
    {
        public List<Employee> employees = new List<Employee>();

        public EmployeeRegister()
        {
            generateDummyEmployees();
        }

        public void AddEmployee(Employee employee) 
        //tar imot variabel employee av type Employee Class
        {

        }
        public void ShowAllEmployees()
        {
            foreach (var employee in employees)
            {
                employee.PrintInfo();
            }
        }

        public void ShowEmployeesOnDuty()
        {
            foreach (var employee in employees)
            {
                if (employee.IsOnDuty == true)
                {
                    employee.PrintInfo();
                }
            }
        }

        public void ShowEmployeesByDepartment(string department)
        {
            foreach (var employee in employees)
            {
                if (employee._department == department)
                {
                    employee.PrintInfo();
                }
            }

        }

        public void generateDummyEmployees()
        {
            employees.Add(new Employee("Per", "Lege", "Blokk A", true));
        }
    }
}
