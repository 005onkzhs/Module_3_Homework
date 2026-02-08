using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0402
{
    public interface IMessageSender
    {
        void Send(string message);
    }

    public class EmailSender : IMessageSender
    {
        public void Send(string message)
        {
            Console.WriteLine("Email sent: " + message);
        }
    }

    public class SmsSender : IMessageSender
    {
        public void Send(string message)
        {
            Console.WriteLine("SMS sent: " + message);
        }
    }

    public class NotificationService
    {
        private readonly List<IMessageSender> _senders;
        public NotificationService(List<IMessageSender> senders)
        {
            _senders = senders;
        }

        public void SendNotification(string message)
        {
            foreach (var sender in _senders)
            {
                sender.Send(message);
            }
        }
    }
}
