using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Strategy
{
    public class HtmlFormatter : IMessageFormatter
    {
        public string Format(string message)
        {
            return $"<p>{message}</p>";
        }
    }
}
