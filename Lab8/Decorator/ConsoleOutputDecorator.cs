using System;

namespace Lab8.Decorator
{
    /// <summary>
    /// ConcreteDecorator — додає поведінку «вивести дані у консоль».
    /// Спочатку викликає обгорнутий об'єкт, потім друкує результат.
    /// </summary>
    public class ConsoleOutputDecorator : ArrayDecorator
    {
        public ConsoleOutputDecorator(INumberArray wrapped) : base(wrapped)
        {
        }

        public override string Display()
        {
            string text = wrapped.Display();

            ConsoleColor oldColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== {0:HH:mm:ss}  {1}", DateTime.Now, wrapped.GetDescription());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(text);
            Console.ForegroundColor = oldColor;
            Console.WriteLine();

            return text;
        }
    }
}
