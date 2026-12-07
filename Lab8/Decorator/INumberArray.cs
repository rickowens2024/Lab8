namespace Lab8.Decorator
{
    /// <summary>
    /// Component (Компонент) — спільний інтерфейс для масиву чисел та всіх його декораторів.
    /// Клієнт працює тільки з цим інтерфейсом і не знає, скільки декораторів «обгорнуто» навколо об'єкта.
    /// </summary>
    public interface INumberArray
    {
        /// <summary>Повертає копію елементів масиву.</summary>
        int[] GetValues();

        /// <summary>Відображає масив і повертає його текстове представлення.</summary>
        string Display();

        /// <summary>Опис ланцюжка обгорток, наприклад: VisualOutputDecorator(NumberArray).</summary>
        string GetDescription();
    }
}
