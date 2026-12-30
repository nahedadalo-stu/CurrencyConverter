namespace CurrencyConverter
{
    partial class HistoryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHistoryTitle = new Label();
            lblCurrency = new Label();
            cmbCurrency = new ComboBox();
            lblFromDate = new Label();
            dtpFrom = new DateTimePicker();
            lblToDate = new Label();
            dtpTo = new DateTimePicker();
            btnShowChart = new Button();
            pnlChart = new Panel();
            lblStats = new Label();
            SuspendLayout();
            // 
            // lblHistoryTitle
            // 
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHistoryTitle.ForeColor = Color.Navy;
            lblHistoryTitle.Location = new Point(19, 21);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(277, 30);
            lblHistoryTitle.TabIndex = 0;
            lblHistoryTitle.Text = "التحليل التاريخي مقابل الدولار";
            // 
            // lblCurrency
            // 
            lblCurrency.AutoSize = true;
            lblCurrency.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCurrency.Location = new Point(199, 74);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new Size(46, 19);
            lblCurrency.TabIndex = 1;
            lblCurrency.Text = "العملة";
            // 
            // cmbCurrency
            // 
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.FormattingEnabled = true;
            cmbCurrency.Location = new Point(251, 74);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new Size(115, 23);
            cmbCurrency.TabIndex = 2;
            // 
            // lblFromDate
            // 
            lblFromDate.AutoSize = true;
            lblFromDate.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblFromDate.ForeColor = Color.Black;
            lblFromDate.Location = new Point(19, 74);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(59, 19);
            lblFromDate.TabIndex = 3;
            lblFromDate.Text = "من تاريخ";
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "dd-MM-yyyy";
            dtpFrom.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(93, 74);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(88, 23);
            dtpFrom.TabIndex = 4;
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblToDate.Location = new Point(19, 116);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(63, 19);
            lblToDate.TabIndex = 5;
            lblToDate.Text = "إلى تاريخ";
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "dd-MM-yyyy";
            dtpTo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(93, 116);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(88, 23);
            dtpTo.TabIndex = 6;
            // 
            // btnShowChart
            // 
            btnShowChart.BackColor = Color.Navy;
            btnShowChart.FlatStyle = FlatStyle.Flat;
            btnShowChart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnShowChart.ForeColor = Color.White;
            btnShowChart.Location = new Point(251, 110);
            btnShowChart.Name = "btnShowChart";
            btnShowChart.Size = new Size(115, 29);
            btnShowChart.TabIndex = 7;
            btnShowChart.Text = "عرض الرسم";
            btnShowChart.UseVisualStyleBackColor = false;
            btnShowChart.Click += btnShowChart_Click;
            // 
            // pnlChart
            // 
            pnlChart.BorderStyle = BorderStyle.FixedSingle;
            pnlChart.Location = new Point(19, 165);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(347, 167);
            pnlChart.TabIndex = 8;
            pnlChart.Paint += pnlChart_Paint;
            // 
            // lblStats
            // 
            lblStats.AutoSize = true;
            lblStats.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStats.ForeColor = Color.Black;
            lblStats.Location = new Point(19, 362);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(220, 15);
            lblStats.TabIndex = 9;
            lblStats.Text = "عدد الأيام: 0 | أدنى: - | أعلى: - | المتوسط: -";
            // 
            // HistoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblStats);
            Controls.Add(pnlChart);
            Controls.Add(btnShowChart);
            Controls.Add(dtpTo);
            Controls.Add(lblToDate);
            Controls.Add(dtpFrom);
            Controls.Add(lblFromDate);
            Controls.Add(cmbCurrency);
            Controls.Add(lblCurrency);
            Controls.Add(lblHistoryTitle);
            Name = "HistoryForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "Currency Converter Application";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHistoryTitle;
        private Label lblCurrency;
        private ComboBox cmbCurrency;
        private Label lblFromDate;
        private DateTimePicker dtpFrom;
        private Label lblToDate;
        private DateTimePicker dtpTo;
        private Button btnShowChart;
        private Panel pnlChart;
        private Label lblStats;
    }
}