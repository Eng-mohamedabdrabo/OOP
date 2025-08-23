using OOPAssignments.Q3.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Q3.Classes
{
    internal class EmailNotificationService : INotificationService
    {
        public  void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"[Email] Sending to {recipient}: {message}");
        }
    }
}
