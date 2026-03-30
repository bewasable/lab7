using lab7.Observer;
using lab7.Strategy;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Template
{
    public abstract class NotificationSender : IObserver
    {
        protected IMessageFormatter formatter;

        public NotificationSender(IMessageFormatter formatter)
        {
            this.formatter = formatter;
        }

        public void Update(string message)
        {
            string formatted = formatter.Format(message);
            Send(formatted);
        }

        protected abstract void Send(string message);
    }
}
