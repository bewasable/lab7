using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Observer
{
    public interface ISubject
    {
        void Subscribe(IObserver observer);
        void Unsubscribe(IObserver observer);
        void Notify(string message);
    }
}
