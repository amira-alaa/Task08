using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08.AuthServices
{
    internal class Users
    {
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; }
        //public Users(string userName, string password, string role)
        //{
        //    UserName = userName;
        //    Password = password;
        //    Role = role;
        //}
        public override string ToString()
        {
            return $"UserName: {UserName}, Password: {Password}, Role: {Role}";
        }
    }
}
