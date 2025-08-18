using OOPAssignments.Structs;

namespace OOPAssignments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Person p01 = new Person(age:26 , name:"Mohamed");
            //Person p02= new Person(age:40 , name:"Ahmed");
            //Person p03 = new Person(age:39 , name:"Abdelhaliem");

            //Person[] people = { p01, p02, p03, };

            //for (int i = 0; i < people.Length; i++)
            //{
            //    Console.WriteLine($"Person {i + 1} : {people[i]}");
            //    Console.WriteLine("-------------------------------");
            //}
            #endregion

            #region Q2
            //Console.Write("Enter Point1 X : ");
            //bool isX1Parsed = int.TryParse(Console.ReadLine(), out int x1);
            //Console.Write("Enter Point1 Y : ");
            //bool isY1Parsed = int.TryParse(Console.ReadLine(), out int y1);
            //Console.Write("Enter Point2 X : ");
            //bool isX2Parsed = int.TryParse(Console.ReadLine(), out int x2);
            //Console.Write("Enter Point2 Y : ");
            //bool isY2Parsed = int.TryParse(Console.ReadLine(), out int y2);
            //Console.WriteLine("--------------------------------------");
            //Point p01 = new Point(x: x1, y: y1);
            //Point p02 = new Point(x: x2, y: y2);

            //int x = p01.GetXDistance(p01, p02);
            //int y = p01.GetYDistance(p01, p02);
            //Console.WriteLine($"distance between point1 and point2 = ({x},{y})");
            #endregion

            #region Q3
            //Console.WriteLine("Enter First Person Name And Age");
            //Console.Write("Name : ");
            //string name1 = Console.ReadLine();
            //Console.Write("Age : ");
            //bool isAge1Parsed =  int.TryParse(Console.ReadLine() , out int age1);
            //Console.Clear();
            //Console.WriteLine("Enter Second Person Name And Age");
            //Console.Write("Name : ");
            //string name2 = Console.ReadLine();
            //Console.Write("Age : ");
            //bool isAge2Parsed = int.TryParse(Console.ReadLine(), out int age2);
            //Console.Write("Name : ");
            //Console.Clear();
            //Console.WriteLine("Enter Third Person Name And Age");
            //Console.Write("Name : ");
            //string name3 = Console.ReadLine();
            //Console.Write("Age : ");
            //bool isAge3Parsed = int.TryParse(Console.ReadLine(), out int age3);
            //Person p01 = new Person(name: name1 , age:age1);
            //Person p02 = new Person(name:name2, age: age2);
            //Person p03 = new Person(name: name3, age: age3);
            //Person[] people = { p01, p02, p03 };
            //int age = 0;
            //string name = "";
            //for (int i = 0; i < people.Length; i++)
            //{
            //    age = people[i].Age;
            //    if (people[i].Age > age)
            //        age = people[i].Age;
            //    name = people[i].Name;
            //}
            //Console.WriteLine($"Oldest person is {name} with age {age}");
            #endregion

            #region Q4
            //Rectangle rectangle = new Rectangle();
            //rectangle.Height = 4;
            //rectangle.Width = 2;
            //Console.WriteLine(rectangle); // i overrided ToString() Method To Show Dimensions And Area
            #endregion
        }
    }
}
