using lab7.Observer;
using lab7.Strategy;
using lab7.Template;

namespace lab7
{
    class Program
    {
        static void Main()
        {
            var system = new MonitoringSystem();

            // стратегии (форматы)
            var text = new TextFormatter();
            var json = new JsonFormatter();

            // подписчики
            var console = new ConsoleSender(text);
            var file = new FileSender(json);

            system.Subscribe(console);
            system.Subscribe(file);

            // имитация работы
            for (int i = 0; i < 5; i++)
            {
                system.CheckSystem();
            }
        }
    }
}