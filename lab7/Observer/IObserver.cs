using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Observer
{
    public interface IObserver
    {
        void Update(string message);
    }
}
