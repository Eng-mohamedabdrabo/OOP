using OOPAssignments.Q2.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Q2.Classes
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
       public User User { get; set; }
        public bool AuthenticateUser(string username, string password)
        {
            return User.UserName == username && User.Password == password;
         }

        public bool AuthorizeUser(string username, string role)
        {
            return User.UserName == username && User.Role == role;
        }
    }
}
