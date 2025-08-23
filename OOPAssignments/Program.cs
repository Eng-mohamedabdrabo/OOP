using OOPAssignments.Q2.Classes;
using OOPAssignments.Q3.Classes;
using OOPAssignments.Q3.Interfaces;

namespace OOPAssignments
{

    internal class Program
    {
        public static void ProcessNotification(INotificationService notificationService, string recipient, string message)
        {
            notificationService.SendNotification(recipient, message);
        }
        static void Main(string[] args)
        {
            #region Q1
            //Circle circle = new Circle(2);
            //Console.WriteLine(circle.DisplayShapeInfo());

            //Rectangle rectangle = new Rectangle(2, 4);
            //Console.WriteLine(rectangle.DisplayShapeInfo());
            #endregion

            #region Q2
            //User user = new User("mo", "1234", "admin");

            //BasicAuthenticationService basicAuthenticationService = new BasicAuthenticationService();

            //basicAuthenticationService.User = user;
            //Console.WriteLine(basicAuthenticationService.AuthenticateUser("mo", "1234"));
            //Console.WriteLine(basicAuthenticationService.AuthorizeUser("m0o" , "admin"));
            #endregion

            #region Q3
            //INotificationService notificationService = new EmailNotificationService();
            //SmsNotificationService smsService = new SmsNotificationService();
            //PushNotificationService pushNotificationService = new PushNotificationService();

            //ProcessNotification(notificationService, "Mohamed", "Hello");
            //ProcessNotification(smsService, "Mohamed", "Hello");
            //ProcessNotification(pushNotificationService, "Mohamed", "Hello");
            #endregion
        }
    }
}
