using OOPAssignments.Q1.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Q1.Classes
{
    internal class Rectangle : IRectangle
    {
     
        public double Area {get ;set;}
        public double Width { get ; set ; }
        public double Height { get ; set ; }

        public Rectangle(double width ,double height)
        {
            Height = height ;
            Width = width ;
            Area = width*height ;
        }

        public string DisplayShapeInfo()
        {
            return $"Rectangle: Width = {Width}, Height = {Height}, Area = {Area}";
        }
    }
}
