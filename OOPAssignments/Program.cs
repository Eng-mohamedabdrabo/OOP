using OOPAssignments.Enums;

namespace OOPAssignments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 
            //foreach (string name in Enum.GetNames(typeof(WeekDays))) //بحثت عن ازاي اعمل loop جوا Enum
            //    Console.WriteLine(name);
            #endregion

            #region Q2 
            //CeasOn ceasOn = new CeasOn();
            //object yearClass;
            //bool isParsed;

            //do
            //{
            //    Console.WriteLine("Enter A Season");
            //    string userInput = Console.ReadLine();
            //    string normalizedInput = char.ToUpper(userInput[0]) + userInput.Substring(1).ToLower(); //بحثت عن دي كمان
            //    isParsed =  Enum.TryParse(typeof(CeasOn), normalizedInput, out yearClass);
            //}
            //while (!isParsed || yearClass is null);
            //    ceasOn = (CeasOn)yearClass;
            //if(ceasOn == CeasOn.Spring )
            //    Console.WriteLine("Spring Months Are march to may");
            //else if(ceasOn == CeasOn.Summer)
            //    Console.WriteLine("Summer Months Are june to august");
            //else if (ceasOn == CeasOn.Autumn)
            //    Console.WriteLine("Autumn Months Are September to November");
            //else if (ceasOn == CeasOn.Winter)
            //    Console.WriteLine("Winter Months Are December to February");
            #endregion

            #region Q3
            //string answer;
            //Permissions permissions = new Permissions();
            //string answerOfAdding;
            //string answerOfRemoving;

            //do
            //{
            //    Console.Clear();
            //    Console.WriteLine("What do you Want To do?");
            //    Console.WriteLine("choose 1 , 2 or 3");
            //    Console.WriteLine("------------------------");
            //    Console.WriteLine("1.Add a permission");
            //    Console.WriteLine("2.Remove a permission");
            //    answer = Console.ReadLine();
            //    if(answer is null)
            //        Console.WriteLine("please input valid value 1 or 2 ");
            //}
            //while (answer is null);
            //Console.Clear();

            //if (answer == "1")
            //{
            //    Console.WriteLine("What Permission you want to add?");
            //    Console.WriteLine("Answer with 1 , 2 , 3 or 4");
            //    Console.WriteLine("--------------------------------");
            //    Console.WriteLine("1.Read");
            //    Console.WriteLine("2.Write");
            //    Console.WriteLine("3.Delete");
            //    Console.WriteLine("4.Execute");
            //    answerOfAdding = Console.ReadLine();
            //    Console.Clear();
            //    bool isTrue = true;
            //    do
            //    {
            //        if (answerOfAdding == "1")
            //        {
            //            permissions |= Permissions.Read;
            //        }
            //        else if (answerOfAdding == "2")
            //        {
            //            permissions |= Permissions.write;
            //        }
            //        else if (answerOfAdding == "3")
            //        {
            //            permissions |= Permissions.Delete;
            //        }
            //        else if (answerOfAdding == "4")
            //        {
            //            permissions |= Permissions.Execute;
            //        }
            //        else
            //        {
            //            Console.WriteLine("Sorry not invalid input please insert valid num");
            //        }
            //    }
            //    while (!isTrue);
            //}
            //else if (answer == "2")
            //{
            //    Console.WriteLine("What Permission you want to remove?");
            //    Console.WriteLine("Answer with 1 , 2 , 3 or 4");
            //    Console.WriteLine("--------------------------------");
            //    Console.WriteLine("1.Read");
            //    Console.WriteLine("2.Write");
            //    Console.WriteLine("3.Delete");
            //    Console.WriteLine("4.Execute");
            //    answerOfRemoving = Console.ReadLine();
            //    Console.Clear();
            //    bool isTrue = true;
            //    do
            //    {
            //        if (answerOfRemoving == "1")
            //        {
            //            permissions &= Permissions.Read;
            //        }
            //        else if (answerOfRemoving == "2")
            //        {
            //            permissions &= Permissions.write;
            //        }
            //        else if (answerOfRemoving == "3")
            //        {
            //            permissions &= Permissions.Delete;
            //        }
            //        else if (answerOfRemoving == "4")
            //        {
            //            permissions &= Permissions.Execute;
            //        }
            //        else
            //        {
            //            Console.WriteLine("Sorry not invalid input please insert valid num");
            //        }
            //    }
            //    while (!isTrue);
            //}
            //Console.WriteLine($"permission to the user is {permissions}");
            #endregion

            #region Q4
            //Colors color = new Colors();
            //Console.WriteLine("Enter a color");
            //  bool isParsed = Enum.TryParse(Console.ReadLine(), out color);
            //if (isParsed)
            //{
            //    if (color == Colors.Red || color == Colors.Green || color == Colors.Blue)
            //    {
            //        Console.WriteLine("it's a primary color");
            //    }
            //    else
            //    {
            //        Console.WriteLine("it's not a primary color");
            //    }
            //}
            #endregion
        }
    }
}

