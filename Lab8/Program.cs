using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Lab8
{
    internal static class Program
    {
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport("user32.dll")]
        private static extern bool DeleteMenu(IntPtr hMenu, uint uPosition, uint uFlags);

        private const uint SC_CLOSE = 0xF060;
        private const uint MF_BYCOMMAND = 0x0000;

        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Відкриваємо консольне вікно поруч із формою — туди пише ConsoleOutputDecorator.
            AllocConsole();
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Lab8 — консольний вивід декоратора";

            // Закриття консолі «хрестиком» завершило б увесь процес, тому прибираємо цю кнопку.
            IntPtr consoleWindow = GetConsoleWindow();
            if (consoleWindow != IntPtr.Zero)
                DeleteMenu(GetSystemMenu(consoleWindow, false), SC_CLOSE, MF_BYCOMMAND);

            Console.WriteLine("Консоль готова. Оберіть декоратори у вікні та натисніть «Показати».");
            Console.WriteLine();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
