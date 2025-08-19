using OOPAssignments.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Classes
{
    internal class Employees
    {
        public Employees(int id, string? name, Gender gender, double salary, SecurityLevel securityLevel, DateOnly hiringDate)
        {
            Id = id;
            Name = name;
            Gender = gender;
            Salary = salary;
            SecurityLevel = securityLevel;
            HiringDate = hiringDate;
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public Gender Gender { get; set; }
        public double Salary { get; set; }
        public SecurityLevel SecurityLevel { get; set; }
        public DateOnly HiringDate { get; set; }

        public override string ToString()
        {
            return $"Id : {Id} \nName : {Name} \nGender{Gender} \nSecurityLevel : {SecurityLevel} \nSalary: {String.Format("{0:C}", Salary)} \nHiring Date : {HiringDate}";
        }
    }
}
