using OOPAssignments.Q1.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Q1.Classes
{
    internal class Circle : ICircle
    {
        public double Radius { get; set; }
        public double Area { get; set; }
        public Circle(int r) 
        {
            Radius = r;
            Area = Math.PI * r * r;
        }
        

        public string DisplayShapeInfo()
        {
           return $"Circle with radius {Radius}, area {Area}";
        }
    }
}
