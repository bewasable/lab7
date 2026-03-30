using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Observer
{
    public class MonitoringSystem : ISubject
    {
        private List<IObserver> observers = new();

        public void Subscribe(IObserver observer)
        {
            observers.Add(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void Notify(string message)
        {
            foreach (var obs in observers)
            {
                obs.Update(message);
            }
        }

        // имитация мониторинга
        public void CheckSystem()
        {
            Console.WriteLine("Checking system...");

            int cpu = new Random().Next(0, 100);

            if (cpu > 70)
            {
                Notify($"High CPU usage: {cpu}%");
            }
        }
    }
}
