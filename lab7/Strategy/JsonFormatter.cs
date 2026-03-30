using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Strategy
{
    public class JsonFormatter : IMessageFormatter
    {
        public string Format(string message)
        {
            return $"{{ \"message\": \"{message}\" }}";
        }
    }
}
