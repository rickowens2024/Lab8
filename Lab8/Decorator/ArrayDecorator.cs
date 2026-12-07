using System;

namespace Lab8.Decorator
{
    /// <summary>
    /// Decorator (Базовий декоратор) — реалізує той самий інтерфейс, що й масив,
    /// і зберігає посилання на обгорнутий об'єкт. За замовчуванням усі виклики
    /// просто делегуються далі; конкретні декоратори перевизначають потрібні методи.
    /// </summary>
    public abstract class ArrayDecorator : INumberArray
    {
        protected readonly INumberArray wrapped;

        protected ArrayDecorator(INumberArray wrapped)
        {
            if (wrapped == null) throw new ArgumentNullException(nameof(wrapped));
            this.wrapped = wrapped;
        }

        public virtual int[] GetValues()
        {
            return wrapped.GetValues();
        }

        public virtual string Display()
        {
            return wrapped.Display();
        }

        public virtual string GetDescription()
        {
            return GetType().Name + "(" + wrapped.GetDescription() + ")";
        }
    }
}
