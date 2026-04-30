using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Management_Library.Domain.Entities;
using Management_Library.Domain.Interfaces;

namespace Management_Library.Application.Services
{
    public class ConsoleNotification : INotificationService
    {
        public void Send(string message, int memberId)
        {
            //send message to a specific member
            Console.WriteLine($"[NOTIFICATION to {memberId}] {message}");
        }
    }
}
