using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class ConvertForm : Form
    {
        // نخزن أحدث ملف أسعار وأسعار العملات مقابل الدولار
        private Dictionary<string, decimal> _latestRates = new Dictionary<string, decimal>();
        private string _latestDateText = "";

        // قائمة العملات المتاحة
        private readonly string[] _currencies = new string[]
        {
            "USD", "ILS", "JOD", "EGP", "SAR", "AED", "KWD", "QAR", "BHD", "OMR", "TRY"
        };

        public ConvertForm()
        {
            InitializeComponent();
            LoadCurrenciesCombo();
            LoadLatestRatesFile();
        }

        // تعبئة قوائم العملات (من عملة / إلى عملة)
        private void LoadCurrenciesCombo()
        {
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            foreach (string cur in _currencies)
            {
                cmbFrom.Items.Add(cur);
                cmbTo.Items.Add(cur);
            }

            if (cmbFrom.Items.Count > 0) cmbFrom.SelectedItem = "USD";
            if (cmbTo.Items.Count > 0) cmbTo.SelectedItem = "ILS";
        }

        // قراءة أحدث ملف JSON من مجلد Data وتحديث تاريخ الأسعار
        private void LoadLatestRatesFile()
        {
            string folderPath = Path.Combine(Application.StartupPath, "Data");
            if (!Directory.Exists(folderPath))
            {
                lblLatestDate.Text = "أحدث تاريخ للأسعار: غير متوفر";
                return;
            }

            DateTime latestDate = DateTime.MinValue;
            DailyRateFile latestFile = null;

            foreach (string file in Directory.GetFiles(folderPath, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);
                    DailyRateFile data = JsonSerializer.Deserialize<DailyRateFile>(json);

                    if (data != null && data.@base == "USD" && data.rates != null && data.rates.Count > 0 &&
                        DateTime.TryParseExact(data.date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                    {
                        if (dt > latestDate)
                        {
                            latestDate = dt;
                            latestFile = data;
                        }
                    }
                }
                catch
                {
                    // تجاهل أي ملف تالف أثناء التحميل التلقائي
                }
            }

            if (latestFile != null)
            {
                _latestRates = latestFile.rates;
                _latestDateText = latestDate.ToString("yyyy-MM-dd");
                lblLatestDate.Text = "أحدث تاريخ للأسعار: " + _latestDateText;
                CalculateConversion(showValidationMessage: false);
            }
            else
            {
                lblLatestDate.Text = "أحدث تاريخ للأسعار: غير متوفر";
            }
        }

        // تنفيذ عملية التحويل وعرض النتيجة وسعر الصرف
        private void CalculateConversion(bool showValidationMessage)
        {
            if (_latestRates.Count == 0 || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                if (showValidationMessage)
                    MessageBox.Show("لا توجد بيانات أسعار متاحة للتحويل.");
                return;
            }

            string inputText = txtAmount.Text.Trim();
            if (!decimal.TryParse(inputText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount) &&
                !decimal.TryParse(inputText, NumberStyles.Any, CultureInfo.CurrentCulture, out amount))
            {
                if (showValidationMessage)
                    MessageBox.Show("يرجى إدخال مبلغ رقمي صحيح.");
                return;
            }

            if (amount <= 0)
            {
                if (showValidationMessage)
                    MessageBox.Show("يجب أن يكون المبلغ أكبر من صفر.");
                return;
            }

            string fromCur = cmbFrom.SelectedItem.ToString();
            string toCur = cmbTo.SelectedItem.ToString();

            if (!_latestRates.ContainsKey(fromCur) || !_latestRates.ContainsKey(toCur))
            {
                if (showValidationMessage)
                    MessageBox.Show("سعر الصرف لإحدى العملات المختارة غير متوفر.");
                return;
            }

            decimal fromRate = _latestRates[fromCur];
            decimal toRate = _latestRates[toCur];

            // التحويل عبر الدولار كعملة أساس
            decimal amountInUsd = amount / fromRate;
            decimal convertedAmount = amountInUsd * toRate;
            decimal directRate = toRate / fromRate;

            txtResult.Text = convertedAmount.ToString("0.0000") + " " + toCur;
            lblRateInfo.Text = $"1 {fromCur} = {directRate:0.000000} {toCur}";
        }

        // زر تحويل
        private void btnConvert_Click(object sender, EventArgs e)
        {
            CalculateConversion(showValidationMessage: true);
        }

        // زر تبديل العملات
        private void btnSwap_Click(object sender, EventArgs e)
        {
            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;

            CalculateConversion(showValidationMessage: false);
        }

        // زر إضافة للمفضلة
        private void btnFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            string pair = $"{cmbFrom.SelectedItem} -> {cmbTo.SelectedItem}";
            MessageBox.Show("تمت إضافة زوج العملات إلى المفضلة: " + pair);
        }
    }
}