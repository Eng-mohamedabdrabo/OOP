using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Classes
{
    internal class Point : IComparable<Point> , ICloneable
    {
        public Point(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public Point(int x, int y) : this(x, y,0) { }

        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
        public override string ToString()
        {
            return $"Point Coordinates: ({X},{Y},{Z})";
        }

        public int CompareTo(Point? other)
        {
            int cmp = X.CompareTo(other!.X);
            if (cmp == 0) cmp = Y.CompareTo(other.Y);
            return cmp;
        }

        public object Clone()
        {
            return new Point(X, Y, Z);
        }

        public static bool operator ==(Point a, Point b)
        {
            if (a.X == b.X && a.Y == b.Y && a.Z == b.Z && a is not null || b is not null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool operator != (Point a, Point b) => !(a == b);
    }
}
