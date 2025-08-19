using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Classes
{
    internal class Duration
    {

        public Duration(int input)
        {
            Hours = input/3600 ;
            Minutes = (input % 3600) / 60;
            Seconds = input % 60;
        }

        public Duration() { }

        public Duration(int hours, int minutes, int seconds) 
        {
            Hours = hours; 
            Minutes = minutes;
            Seconds = seconds;
        }

        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public static Duration operator +(Duration right, Duration left)
        {
            return new Duration()
            {
                Hours = left.Hours + right.Hours,
                Minutes = left.Minutes + right.Minutes,
                Seconds = left.Seconds + right.Seconds,
            };
        }

        public static Duration operator -(Duration right, Duration left)
        {
            return new Duration()
            {
                Hours = left.Hours - right.Hours,
                Minutes = left.Minutes - right.Minutes,
                Seconds = left.Seconds - right.Seconds,
            };
        }

        public static Duration operator +(Duration right, int left)
        {
            return new Duration()
            {
                Hours = left/3600 + right.Hours,
                Minutes = (left%3600)/60 + right.Minutes,
                Seconds = left%60 + right.Seconds,
            };
        }

        public static Duration operator +(int right, Duration left)
        {
            return new Duration()
            {
                Hours = left.Hours + right/3600,
                Minutes = left.Minutes + (right % 3600)/ 60,
                Seconds = left.Seconds + right%60,
            };
        }

        public static Duration operator ++( Duration obj)
        {
            return new Duration() 
            {
                Hours = obj.Hours,
                Minutes = obj.Minutes+1,
                Seconds = obj.Seconds
            };
        }

        public static Duration operator --(Duration obj)
        {
            return new Duration()
            {
                Hours = obj.Hours,
                Minutes = obj.Minutes - 1,
                Seconds = obj.Seconds
            };
        }

        public static string operator >(Duration left, Duration right)
        {
            if (left.Seconds > right.Seconds && left.Minutes > right.Minutes && left.Hours > left.Hours)
            {
                return "True";
            }
            else
            {
                return "False";
            }
        }

        public static string operator <(Duration left , Duration right)
        {
            if (left.Seconds < right.Seconds && left.Minutes < right.Minutes && left.Hours < left.Hours)
            {
                return "True";
            }
            else
            {
                return "False";
            }
        }

        public static string operator >=(Duration left, Duration right)
        {
            if (left.Seconds >= right.Seconds && left.Minutes >= right.Minutes && left.Hours >= left.Hours)
            {
                return "True";
            }
            else
            {
                return "False";
            }
        }

        public static string operator <=(Duration left, Duration right)
        {
            if (left.Seconds <= right.Seconds && left.Minutes <= right.Minutes && left.Hours <= left.Hours)
            {
                return "True";
            }
            else
            {
                return "False";
            }
        }

        public static explicit operator DateTime(Duration obj)
        {
            return new DateTime(obj.Hours, obj.Minutes, obj.Seconds);
        }
        public override string ToString()
        {
            return Hours>=1?$"Hours: {Hours} , Minutes: {Minutes} , Seconds: {Seconds}": $"Minutes: {Minutes} , Seconds: {Seconds}";
        }
    }
}
