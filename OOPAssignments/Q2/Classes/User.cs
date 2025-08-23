using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Q2.Classes
{
    internal class User 
    {
        public User(string userName, string password, string role)
        {
            UserName = userName;
            Password = password;
            Role = role;
        }

        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }



       
    }
}
