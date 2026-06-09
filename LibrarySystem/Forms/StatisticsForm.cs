using LibrarySystem.Controllers;
using LibrarySystem.Models;

namespace LibrarySystem.Forms
{
    /// <summary>
    /// Форма статистики. Демонстрирует наблюдателя: при изменении данных в
    /// контроллере график перерисовывается средствами GDI+.
    /// </summary>
    public class StatisticsForm : Form
    {
        private readonly BookController _bookController;
        private readonly Panel _chart;

        public StatisticsForm(BookController bookController)
        {
            _bookController = bookController;

            Text = "Статистика по жанрам";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(640, 420);
            Font = new Font("Segoe UI", 9f);

            _chart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            _chart.Paint += Chart_Paint;
            Controls.Add(_chart);

            _bookController.DataChanged += OnDataChanged;
            FormClosed += (s, e) => _bookController.DataChanged -= OnDataChanged;
        }

        private void OnDataChanged(object sender, EventArgs e) => _chart.Invalidate();

        private void Chart_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var data = Enum.GetValues<Genre>()
                .Select(genre => (Genre: genre, Count: _bookController.Books.Count(b => b.Genre == genre)))
                .ToList();

            int max = Math.Max(1, data.Max(d => d.Count));
            int marginLeft = 110, marginBottom = 40, marginTop = 30;
            int chartHeight = _chart.Height - marginBottom - marginTop;
            int barHeight = 24, gap = 14;
            int y = marginTop;

            using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
            g.DrawString("Количество книг по жанрам", titleFont, Brushes.Black, marginLeft, 6);

            var colors = new[] { Color.SteelBlue, Color.SeaGreen, Color.IndianRed, Color.Goldenrod, Color.MediumPurple, Color.Teal, Color.Gray };

            for (int i = 0; i < data.Count; i++)
            {
                var (genre, count) = data[i];
                int barWidth = (int)((double)count / max * (_chart.Width - marginLeft - 80));
                var color = colors[i % colors.Length];

                g.DrawString(genre.ToString(), Font, Brushes.Black, 8, y + 4);
                using (var brush = new SolidBrush(color))
                    g.FillRectangle(brush, marginLeft, y, Math.Max(barWidth, 1), barHeight);
                g.DrawString(count.ToString(), Font, Brushes.Black, marginLeft + Math.Max(barWidth, 1) + 6, y + 4);

                y += barHeight + gap;
                if (y > marginTop + chartHeight) break;
            }
        }
    }
}
