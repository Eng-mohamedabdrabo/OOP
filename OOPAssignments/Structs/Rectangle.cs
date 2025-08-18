using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Structs
{
    internal class Rectangle
    {
        private double _height;
        private double _width;

        public double Height
        {
            get => _height;
            set
            {
                if (value <= 0)// بحثت عنها
                    throw new ArgumentOutOfRangeException(nameof(Height), "Height must be positive.");
                _height = value;
            }
        }

        public double Width
        {
            get => _width;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Width), "Width must be positive.");
                _width = value;
            }
        }

        public double Area
        {
            get => Height * Width;
        }

        public override string ToString()
        {
            return $"Height = {Height} , Width = {Width} , Area = {Area}";
        }


    }
}
