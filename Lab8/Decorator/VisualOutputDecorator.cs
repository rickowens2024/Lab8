using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab8.Decorator
{
    /// <summary>
    /// ConcreteDecorator — додає поведінку «показати дані у вікні»:
    /// текст потрапляє у TextBox, а значення малюються стовпчиковою діаграмою у PictureBox.
    /// </summary>
    public class VisualOutputDecorator : ArrayDecorator
    {
        private readonly TextBox textBox;
        private readonly PictureBox chart;

        public VisualOutputDecorator(INumberArray wrapped, TextBox textBox, PictureBox chart) : base(wrapped)
        {
            if (textBox == null) throw new ArgumentNullException(nameof(textBox));
            if (chart == null) throw new ArgumentNullException(nameof(chart));
            this.textBox = textBox;
            this.chart = chart;
        }

        public override string Display()
        {
            string text = wrapped.Display();
            textBox.Text = text;
            DrawChart(GetValues());
            return text;
        }

        private void DrawChart(int[] data)
        {
            int width = Math.Max(1, chart.ClientSize.Width);
            int height = Math.Max(1, chart.ClientSize.Height);
            var bitmap = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(bitmap))
            using (var font = new Font("Segoe UI", 8f))
            using (var barBrush = new SolidBrush(Color.FromArgb(70, 130, 200)))
            using (var negBrush = new SolidBrush(Color.FromArgb(210, 90, 80)))
            using (var axisPen = new Pen(Color.Gray))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                if (data.Length == 0)
                {
                    g.DrawString("Масив порожній", font, Brushes.Gray, 10, 10);
                }
                else
                {
                    const int padding = 20;
                    int max = Math.Max(0, MaxOf(data));
                    int min = Math.Min(0, MinOf(data));
                    double range = Math.Max(1, (double)max - min);

                    float plotHeight = height - 2 * padding;
                    float zeroY = padding + (float)(max / range * plotHeight);
                    float slot = (float)(width - 2 * padding) / data.Length;
                    float barWidth = Math.Max(2f, slot * 0.7f);

                    g.DrawLine(axisPen, padding, zeroY, width - padding, zeroY);

                    for (int i = 0; i < data.Length; i++)
                    {
                        float barHeight = (float)(Math.Abs((double)data[i]) / range * plotHeight);
                        float x = padding + i * slot + (slot - barWidth) / 2;
                        float top = data[i] >= 0 ? zeroY - barHeight : zeroY;
                        g.FillRectangle(data[i] >= 0 ? barBrush : negBrush, x, top, barWidth, Math.Max(1f, barHeight));

                        string label = data[i].ToString();
                        SizeF size = g.MeasureString(label, font);
                        if (size.Width <= slot + 4)
                        {
                            float labelY = data[i] >= 0 ? top - size.Height : top + barHeight;
                            g.DrawString(label, font, Brushes.Black, x + (barWidth - size.Width) / 2, labelY);
                        }
                    }
                }
            }

            Image old = chart.Image;
            chart.Image = bitmap;
            if (old != null) old.Dispose();
        }

        private static int MaxOf(int[] data)
        {
            int m = data[0];
            foreach (int v in data) if (v > m) m = v;
            return m;
        }

        private static int MinOf(int[] data)
        {
            int m = data[0];
            foreach (int v in data) if (v < m) m = v;
            return m;
        }
    }
}
