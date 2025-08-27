using OOPAssignments.Classes;
using OOPAssignments.Second_Project.Classes;

namespace OOPAssignments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region First Project
            //Point P = new Point(10, 10, 10);
            //Console.WriteLine(P.ToString());

            //Console.WriteLine("Enter the First Point");
            //bool isFirstParsed =int.TryParse(Console.ReadLine() ,out int p01);
            //Console.WriteLine("Enter the Second Point");
            //bool isSecondParsed = int.TryParse(Console.ReadLine(), out int p02);
            //Point P = new Point(p01,p02);
            //Console.WriteLine(P);

            //Point P = new Point(10, 10, 10);
            //Point p2 = new Point(10, 10, 10);
            //Console.WriteLine(P==p2);
            //Console.WriteLine(P!=p2);

            //Point[] points =
            //{
            //    new Point(5, 2, 1),
            //    new Point(3, 7, 0),
            //    new Point(3, 2, 4),
            //    new Point(10, 5, 9),
            //    new Point(1, 1, 1)
            //};

            //Array.Sort(points);
            //for(int i =0; i<points.Length; i++)
            //    Console.WriteLine(points[i]);

            #endregion

            #region Second Project
            //Console.WriteLine("Enter user type (Regular, Premium, Guest): ");
            //string userType = Console.ReadLine();

            //Console.Write("Enter your name: ");
            //string userName = Console.ReadLine();

            //User user;
            //switch (userType.ToLower())
            //{
            //    case "regular":
            //        user = new RegularUser(userName);
            //        break;
            //    case "premium":
            //        user = new PremiumUser(userName);
            //        break;
            //    case "guest":
            //        user = new GuestUser(userName);
            //        break;
            //    default:
            //        Console.WriteLine("Invalid user type. Defaulting to Guest.");
            //        user = new GuestUser(userName);
            //        break;
            //}

            //Console.Write("Enter product price: ");
            //decimal price = decimal.Parse(Console.ReadLine());

            //Console.Write("Enter quantity: ");
            //int quantity = int.Parse(Console.ReadLine());

            //Discount discount = user.GetDiscount();
            //decimal discountAmount = 0;

            //if (discount != null)
            //{
            //    discountAmount = discount.CalculateDiscount(price, quantity);
            //    Console.WriteLine($"{user.Name} has {discount.Name}");
            //}
            //else
            //{
            //    Console.WriteLine($"{user.Name} has no discount.");
            //}

            //decimal totalPrice = price * quantity;
            //decimal finalPrice = totalPrice - discountAmount;

            //Console.WriteLine($"Original Price: {totalPrice:C}");
            //Console.WriteLine($"Discount: {discountAmount:C}");
            //Console.WriteLine($"Final Price: {finalPrice:C}");
            #endregion
        }
    }
}

