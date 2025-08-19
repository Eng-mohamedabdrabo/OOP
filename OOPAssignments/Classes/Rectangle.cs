using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Classes
{
    internal class Rectangle
    {
        public int Height { get; set; }
        public int Width { get; set; }

        public Rectangle() { }

        public Rectangle(int height , int width) 
        {
            Height = height;
                
            Width = width;
        }

        public Rectangle(int x)
        {
            Height = x;

            Width = x;
        }

        public override string ToString()
        {
            return $"Width: {Width}, Height: {Height}";
        }
    }
}
