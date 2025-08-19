using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Classes
{
    internal class HiringDate
    {
        public HiringDate(Employees employees)
        {
            Day = employees.HiringDate.Day;

            Month = employees.HiringDate.Month;

            Year = employees.HiringDate.Year;
        }
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public override string ToString()
        {
            return $"This Emp Hired in Day {Day} , Month {Month} , Year {Year}";
        }
    }
}
