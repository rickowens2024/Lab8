using System;
using System.Linq;

namespace Lab8.Decorator
{
    /// <summary>
    /// ConcreteDecorator — додає до відображення статистику масиву
    /// (кількість, сума, мінімум, максимум, середнє).
    /// </summary>
    public class StatisticsDecorator : ArrayDecorator
    {
        public StatisticsDecorator(INumberArray wrapped) : base(wrapped)
        {
        }

        public override string Display()
        {
            return wrapped.Display() + Environment.NewLine + BuildStatistics(GetValues());
        }

        private static string BuildStatistics(int[] data)
        {
            if (data.Length == 0)
                return "Статистика: масив порожній";

            return string.Format(
                "Кількість: {0}; Сума: {1}; Мін: {2}; Макс: {3}; Середнє: {4:0.##}",
                data.Length, data.Sum(x => (long)x), data.Min(), data.Max(), data.Average());
        }
    }
}
