using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab8.Decorator
{
    /// <summary>
    /// ConcreteComponent (Конкретний компонент) — звичайний «Масив чисел».
    /// Нічого не знає про консоль чи вікно, лише зберігає дані та форматує їх у рядок.
    /// </summary>
    public class NumberArray : INumberArray
    {
        private readonly int[] values;

        public NumberArray(IEnumerable<int> values)
        {
            if (values == null) throw new ArgumentNullException(nameof(values));
            this.values = values.ToArray();
        }

        public int[] GetValues()
        {
            return (int[])values.Clone();
        }

        public string Display()
        {
            return Format(values);
        }

        public string GetDescription()
        {
            return "NumberArray";
        }

        /// <summary>Єдиний формат запису масиву, яким користуються і декоратори.</summary>
        public static string Format(int[] data)
        {
            return "[" + string.Join(", ", data) + "]";
        }
    }
}
