using lab7.Strategy;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Template
{
    public class FileSender : NotificationSender
    {
        private string path = "log.txt";

        public FileSender(IMessageFormatter formatter) : base(formatter) { }

        protected override void Send(string message)
        {
            File.AppendAllText(path, message + "\n");
        }
    }
}
