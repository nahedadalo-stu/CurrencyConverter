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
    public partial class RatesForm : Form
    {
        private Dictionary<string, DailyRateFile> _itemsByDateText = new Dictionary<string, DailyRateFile>();

        private Dictionary<string, string> _arabicNames = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" },
            { "ILS", "شيكل" },
            { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" },
            { "SAR", "ريال سعودي" },
            { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" },
            { "QAR", "ريال قطري" },
            { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" },
            { "TRY", "ليرة تركية" }
        };

        public RatesForm()
        {
            InitializeComponent();
            dgvRates.DefaultCellStyle.BackColor = Color.White;
            dgvRates.DefaultCellStyle.ForeColor = Color.Black;
            cmbDates.SelectedIndexChanged += cmbDates_SelectedIndexChanged;
            LoadDefaultData();
            RefreshComboAndGrid();
        }

        private void LoadDefaultData()
        {
            string folderPath = Path.Combine(Application.StartupPath, "Data");
            if (!Directory.Exists(folderPath)) return;

            foreach (string file in Directory.GetFiles(folderPath, "*.json"))
            {
                ReadSingleFile(file, false);
            }
        }

        private bool ReadSingleFile(string filePath, bool showAlert)
        {
            try
            {
                string json = File.ReadAllText(filePath);
                DailyRateFile data = JsonSerializer.Deserialize<DailyRateFile>(json);

                if (data == null || string.IsNullOrWhiteSpace(data.date) || data.@base != "USD" || data.rates == null || data.rates.Count == 0)
                {
                    if (showAlert) MessageBox.Show("ملف JSON غير مطابق للبنية المطلوبة.");
                    return false;
                }

                if (!DateTime.TryParseExact(data.date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                {
                    if (showAlert) MessageBox.Show("صيغة التاريخ في الملف غير صحيحة.");
                    return false;
                }

                string displayDate = dt.ToString("dd-MM-yyyy");
                _itemsByDateText[displayDate] = data;
                return true;
            }
            catch
            {
                if (showAlert) MessageBox.Show("تعذر قراءة ملف JSON.");
                return false;
            }
        }

        private void RefreshComboAndGrid()
        {
            cmbDates.Items.Clear();

            var sortedDates = _itemsByDateText.Keys
                .OrderByDescending(d => DateTime.ParseExact(d, "dd-MM-yyyy", CultureInfo.InvariantCulture))
                .ToList();

            foreach (string d in sortedDates)
            {
                cmbDates.Items.Add(d);
            }

            if (cmbDates.Items.Count > 0)
            {
                cmbDates.SelectedIndex = 0;
                ShowRatesForDate(cmbDates.SelectedItem.ToString());
            }
            else
            {
                dgvRates.Rows.Clear();
                lblCount.Text = "عدد العملات: 0";
            }
        }

        private void ShowRatesForDate(string dateText)
        {
            if (!_itemsByDateText.ContainsKey(dateText)) return;

            DailyRateFile data = _itemsByDateText[dateText];
            dgvRates.Rows.Clear();

            foreach (var pair in data.rates)
            {
                string arabicName = _arabicNames.ContainsKey(pair.Key) ? _arabicNames[pair.Key] : pair.Key;
                dgvRates.Rows.Add(pair.Key, arabicName, pair.Value.ToString("0.0000"));
            }

            lblCount.Text = "عدد العملات: " + data.rates.Count;
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem == null) return;
            ShowRatesForDate(cmbDates.SelectedItem.ToString());
        }

        private void btnImportJson_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON Files (*.json)|*.json";
                ofd.Multiselect = true;

                string dataFolder = Path.Combine(Application.StartupPath, "Data");
                if (Directory.Exists(dataFolder))
                    ofd.InitialDirectory = dataFolder;

                if (ofd.ShowDialog() != DialogResult.OK) return;

                bool added = false;
                foreach (string file in ofd.FileNames)
                {
                    if (ReadSingleFile(file, true))
                        added = true;
                }

                if (added)
                    RefreshComboAndGrid();
            }
        }
    }

    public class DailyRateFile
    {
        public string date { get; set; }
        public string @base { get; set; }
        public Dictionary<string, decimal> rates { get; set; }
    }
}