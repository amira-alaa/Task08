using Task08.AuthServices;
using Task08.Notifications;
using Task08.Shapes;

namespace Task08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            //IShape circle = new Circle()
            //{
            //    Radius = 5
            //};
            //circle.DisplayShapeInfo();

            //IShape rectangle = new Rectangle()
            //{
            //    Width = 4,
            //    Height = 6
            //};
            //rectangle.DisplayShapeInfo();
            #endregion

            #region 2
           
            
            //IAuthenticationService user = new BasicAuthenticationService();
            //if (user.AuthenticateUser("user1", "pass1")) Console.WriteLine("SuccessFull Authentication");
            //else Console.WriteLine("Authentication failed. Please check your username and password.");

            //IAuthenticationService userRole = new BasicAuthenticationService();
            //if (userRole.AuthorizeUser("user1", "Admin")) Console.WriteLine($"this user has Admin Role .");
            //else Console.WriteLine("The user doesn't have this role");

            #endregion

            #region 3
            //INotificationService email = new EmailNotificationService();
            //email.SendNotification("Welcome to our service!", "amira alaa");

            //INotificationService push = new PushNotificationService();
            //push.SendNotification("Welcome to our service!", "amira alaa");

            //INotificationService sms = new SmsNotificationService();
            //sms.SendNotification("Welcome to our service!", "amira alaa");
            #endregion
        }
    }
}
