using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Structs
{
    internal struct Point
    {
        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public int x { get; set; }
        public int y { get; set; }

        public override string ToString()
        {
            return $"X : {x} , Y : {y}" ;
        }

        public int GetXDistance(Point p01, Point p02)
        { 
         return p01.x - p02.x ;
        }
        public int GetYDistance(Point p01, Point p02)
        {
            return p01.y - p02.y;
        }
    }
}
