using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    public class Firm
    {
        public string Name { get; set; }
        public DateTime Data { get; set; }
        public string Profile { get; set; }
        public string DirectorName { get; set; }
        public int Employees { get; set; }
        public string Address { get; set; }

        public List<Employee> Staff {  get; set; } = new List<Employee>();


        public Firm(string name, DateTime dateTime, string profile, string directorName, int employees, string address)
        {
            Name = name;
            Data = dateTime;
            Profile = profile;
            DirectorName = directorName;
            Employees = employees;
            Address = address;
        }
    }

    public class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public double Salary { get; set; }


        public Employee(string name, string position, string phone, string email, double salary)
        {
            Name = name;
            Position = position;
            Phone = phone;
            Email = email;
            Salary = salary;
        }
    }
}
