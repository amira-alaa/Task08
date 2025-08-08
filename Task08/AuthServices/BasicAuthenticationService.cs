using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08.AuthServices
{
    internal class BasicAuthenticationService: IAuthenticationService
    {
        #region Properties
        //public string? UserName { get; set; }
        //public string? Password { get; set; }
        //public string? Role { get; set; }
        Users[] users = new Users[]
            {
                new Users{ UserName = "user1", Password = "pass1", Role = "Admin" },
                new Users{ UserName = "user2", Password = "pass2", Role = "User" },
                new Users{ UserName = "user3", Password = "pass3", Role = "Guest" }
            };

        #endregion



        #region Methods
        public bool AuthenticateUser(string userName, string password)
        {
            bool flag = true;
            for (int i = 0; i < users.Length; i++)
            {
                if (users[i].UserName == userName && users[i].Password == password)
                {
                    flag = true;
                    break;
                }
                else flag = false;
            }
            return flag;
            //if(UserName == userName && Password == password)
            //{
            //    return true;
            //}
            //else
            //{
            //    Console.WriteLine("Authentication failed. Please check your username and password.");
            //    return false;
            //}
        }
        public bool AuthorizeUser(string userName , string r)
        {
            bool flag = true;
            for (int i = 0; i < users.Length; i++)
            {
                if (users[i].UserName == userName && users[i].Role == r)
                {
                    flag = true;
                    break;
                }
                else flag = false;
            }
            return flag;
        }
        #endregion
    }
}
