using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Classes
{
    internal class Complex
    {
        public Complex(int real, int imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public Complex() { }

        public int Real { get; set; }
        public int Imaginary { get; set; }

        public static Complex operator +(Complex left, Complex right)
        {
            return new Complex()
            {
                Real = (left?.Real ?? 0) + (right?.Real ?? 0),
                Imaginary = (left?.Imaginary ?? 0) + (right?.Imaginary ?? 0),
            };
        }
       
        public static Complex operator -(Complex left, Complex right)
        {
            return new Complex()
            {
                Real = (left?.Real??0) - (right?.Real??0),
                Imaginary = (left?.Imaginary??0) - (right?.Imaginary??0),
            };
        }

        public override string ToString()
        {
            return $"{Real} + {Imaginary} i";
        }
    }
}
