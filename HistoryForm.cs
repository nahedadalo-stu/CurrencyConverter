using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class HistoryForm : Form
    {
        private class HistoryPoint
        {
            public DateTime Date { get; set; }
            public decimal Rate { get; set; }
        }

        private readonly SortedDictionary<DateTime, Dictionary<string, decimal>> _archive =
            new SortedDictionary<DateTime, Dictionary<string, decimal>>();

        private List<HistoryPoint> _currentPoints = new List<HistoryPoint>();

        public HistoryForm()
        {
            InitializeComponent();
            LoadRateFiles();
            LoadCurrencies();
            SetDefaultDates();
        }

        private void LoadRateFiles()
        {
            _archive.Clear();

            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(dataFolder))
                return;

            foreach (string file in Directory.GetFiles(dataFolder, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);
                    using JsonDocument doc = JsonDocument.Parse(json);
                    JsonElement root = doc.RootElement;

                    if (!root.TryGetProperty("date", out JsonElement dateEl) ||
                        !root.TryGetProperty("rates", out JsonElement ratesEl))
                        continue;

                    if (!DateTime.TryParseExact(
                            dateEl.GetString(),
                            "yyyy-MM-dd",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime date))
                        continue;

                    var dayRates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                    foreach (JsonProperty prop in ratesEl.EnumerateObject())
                    {
                        if (prop.Value.TryGetDecimal(out decimal val) && val > 0m)
                        {
                            dayRates[prop.Name.ToUpperInvariant()] = val;
                        }
                    }

                    if (dayRates.Count > 0)
                    {
                        _archive[date] = dayRates;
                    }
                }
                catch
                {
                }
            }
        }

        private void LoadCurrencies()
        {
            cmbCurrency.Items.Clear();

            var currencies = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var dayRates in _archive.Values)
            {
                foreach (string code in dayRates.Keys)
                {
                    if (!string.Equals(code, "USD", StringComparison.OrdinalIgnoreCase))
                    {
                        currencies.Add(code);
                    }
                }
            }

            foreach (string code in currencies)
            {
                cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Count > 0)
            {
                cmbCurrency.SelectedIndex = cmbCurrency.Items.Contains("ILS")
                    ? cmbCurrency.Items.IndexOf("ILS")
                    : 0;
            }
        }

        private void SetDefaultDates()
        {
            if (_archive.Count > 0)
            {
                dtpFrom.Value = _archive.Keys.First();
                dtpTo.Value = _archive.Keys.Last();
            }
            else
            {
                dtpFrom.Value = new DateTime(2026, 12, 1);
                dtpTo.Value = new DateTime(2026, 12, 5);
            }
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            if (cmbCurrency.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار عملة أولاً.");
                return;
            }

            DateTime startDate = dtpFrom.Value.Date;
            DateTime endDate = dtpTo.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون أصغر من أو يساوي تاريخ النهاية.");
                return;
            }

            string currency = cmbCurrency.SelectedItem.ToString();
            _currentPoints = new List<HistoryPoint>();

            foreach (var entry in _archive)
            {
                if (entry.Key >= startDate && entry.Key <= endDate &&
                    entry.Value.TryGetValue(currency, out decimal rate))
                {
                    _currentPoints.Add(new HistoryPoint
                    {
                        Date = entry.Key,
                        Rate = rate
                    });
                }
            }

            if (_currentPoints.Count == 0)
            {
                lblStats.Text = "عدد الأيام: 0 | أدنى: - | أعلى: - | المتوسط: -";
                pnlChart.Invalidate();
                MessageBox.Show("لا توجد بيانات متوفرة لهذه العملة ضمن الفترة المحددة.");
                return;
            }

            decimal minRate = _currentPoints.Min(p => p.Rate);
            decimal maxRate = _currentPoints.Max(p => p.Rate);
            decimal avgRate = _currentPoints.Average(p => p.Rate);

            lblStats.Text = $"عدد الأيام: {_currentPoints.Count} | أدنى: {minRate:0.0000} | أعلى: {maxRate:0.0000} | المتوسط: {avgRate:0.0000}";
            pnlChart.Invalidate();
        }

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            if (_currentPoints == null || _currentPoints.Count == 0)
                return;

            int left = 65;
            int right = pnlChart.Width - 30;
            int top = 25;
            int bottom = pnlChart.Height - 40;

            int plotWidth = Math.Max(10, right - left);
            int plotHeight = Math.Max(10, bottom - top);

            decimal minVal = _currentPoints.Min(p => p.Rate);
            decimal maxVal = _currentPoints.Max(p => p.Rate);

            decimal padding = (maxVal - minVal) * 0.15m;
            if (padding == 0m)
                padding = 0.01m;

            decimal yMin = minVal - padding;
            decimal yMax = maxVal + padding;
            decimal yRange = yMax - yMin;

            using Pen axisPen = new Pen(Color.Gray, 1.5f);
            using Pen linePen = new Pen(Color.SteelBlue, 2.5f);
            using Brush pointBrush = new SolidBrush(Color.SteelBlue);
            using Brush textBrush = new SolidBrush(Color.Black);
            using Font labelFont = new Font("Segoe UI", 8.5f);

            g.DrawLine(axisPen, left, top, left, bottom);
            g.DrawLine(axisPen, left, bottom, right, bottom);

            g.DrawString(yMax.ToString("0.0000"), labelFont, textBrush, 5, top - 6);
            g.DrawString(yMin.ToString("0.0000"), labelFont, textBrush, 5, bottom - 8);

            PointF[] pts = new PointF[_currentPoints.Count];
            for (int i = 0; i < _currentPoints.Count; i++)
            {
                float x = (_currentPoints.Count == 1)
                    ? left + plotWidth / 2f
                    : left + (i * (float)plotWidth / (_currentPoints.Count - 1));

                float normalizedY = (float)((_currentPoints[i].Rate - yMin) / yRange);
                float y = bottom - (normalizedY * plotHeight);

                pts[i] = new PointF(x, y);

                string dateLabel = _currentPoints[i].Date.ToString("dd-MM");
                SizeF textSize = g.MeasureString(dateLabel, labelFont);
                g.DrawString(dateLabel, labelFont, textBrush, x - textSize.Width / 2f, bottom + 8);
            }

            if (pts.Length > 1)
            {
                g.DrawLines(linePen, pts);
            }

            foreach (PointF pt in pts)
            {
                g.FillEllipse(pointBrush, pt.X - 4f, pt.Y - 4f, 8f, 8f);
            }
        }
    }
}