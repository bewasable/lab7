using lab7.Strategy;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Template
{
    public class ConsoleSender : NotificationSender
    {
        public ConsoleSender(IMessageFormatter formatter) : base(formatter) { }

        protected override void Send(string message)
        {
            Console.WriteLine($"Console: {message}");
        }
    }
}
