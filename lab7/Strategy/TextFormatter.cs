using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Strategy
{
    public class TextFormatter : IMessageFormatter
    {
        public string Format(string message)
        {
            return $"TEXT: {message}";
        }
    }
}
