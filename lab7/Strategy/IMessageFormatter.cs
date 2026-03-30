using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Strategy
{
    public interface IMessageFormatter
    {
        string Format(string message);
    }
}
