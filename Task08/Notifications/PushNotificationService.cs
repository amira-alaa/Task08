using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08.Notifications
{
    internal class PushNotificationService: INotificationService
    {
        public void SendNotification(string message, string recipient)
        {
            Console.WriteLine($"Push Notification to {recipient}: {message}");
        }
    }
   
}
