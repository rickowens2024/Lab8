using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Lab8.Decorator;

namespace Lab8
{
    public partial class Form1 : Form
    {
        private readonly Random random = new Random();

        public Form1()
        {
            InitializeComponent();
            GenerateRandom();
        }

        private void btnRandom_Click(object sender, EventArgs e)
        {
            GenerateRandom();
        }

        private void chkSort_CheckedChanged(object sender, EventArgs e)
        {
            chkDescending.Enabled = chkSort.Checked;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            int[] numbers;
            string error;
            if (!TryParseNumbers(txtInput.Text, out numbers, out error))
            {
                MessageBox.Show(error, "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Клієнт збирає ланцюжок декораторів навколо базового об'єкта.
            // Кожен наступний декоратор обгортає попередній і працює з ним через INumberArray.
            INumberArray array = new NumberArray(numbers);

            if (chkSort.Checked)
                array = new SortDecorator(array, chkDescending.Checked);
            if (chkStats.Checked)
                array = new StatisticsDecorator(array);
            if (chkConsole.Checked)
                array = new ConsoleOutputDecorator(array);
            if (chkVisual.Checked)
                array = new VisualOutputDecorator(array, txtOutput, picChart);

            lblChain.Text = "Ланцюжок: " + array.GetDescription();

            if (!chkVisual.Checked)
                ClearVisualOutput();

            // Один виклик — а поведінку визначає набір обраних декораторів.
            array.Display();
        }

        private void ClearVisualOutput()
        {
            txtOutput.Text = "VisualOutputDecorator вимкнено — у вікні дані не відображаються.";
            Image old = picChart.Image;
            picChart.Image = null;
            if (old != null) old.Dispose();
        }

        private void GenerateRandom()
        {
            var values = new int[(int)nudCount.Value];
            for (int i = 0; i < values.Length; i++)
                values[i] = random.Next(-20, 100);
            txtInput.Text = string.Join(" ", values);
        }

        private static bool TryParseNumbers(string text, out int[] numbers, out string error)
        {
            var result = new List<int>();
            string[] parts = (text ?? string.Empty).Split(
                new[] { ' ', ',', ';', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string part in parts)
            {
                int value;
                if (!int.TryParse(part, out value))
                {
                    numbers = null;
                    error = "«" + part + "» не є цілим числом.";
                    return false;
                }
                result.Add(value);
            }

            if (result.Count == 0)
            {
                numbers = null;
                error = "Введіть хоча б одне число.";
                return false;
            }

            numbers = result.ToArray();
            error = null;
            return true;
        }
    }
}
