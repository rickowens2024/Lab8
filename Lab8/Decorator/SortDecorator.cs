using System;

namespace Lab8.Decorator
{
    /// <summary>
    /// ConcreteDecorator — сортує масив за зростанням або спаданням.
    /// Змінює дані, які бачать усі наступні декоратори в ланцюжку.
    /// </summary>
    public class SortDecorator : ArrayDecorator
    {
        private readonly bool descending;

        public SortDecorator(INumberArray wrapped, bool descending) : base(wrapped)
        {
            this.descending = descending;
        }

        public override int[] GetValues()
        {
            int[] data = wrapped.GetValues();
            Array.Sort(data);
            if (descending) Array.Reverse(data);
            return data;
        }

        public override string Display()
        {
            return NumberArray.Format(GetValues());
        }
    }
}
