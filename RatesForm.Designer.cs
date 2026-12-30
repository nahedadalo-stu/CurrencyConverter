namespace CurrencyConverter
{
    partial class RatesForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblDate = new Label();
            cmbDates = new ComboBox();
            btnImportJson = new Button();
            dgvRates = new DataGridView();
            colSymbol = new DataGridViewTextBoxColumn();
            colCurrency = new DataGridViewTextBoxColumn();
            colRate = new DataGridViewTextBoxColumn();
            lblCount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRates).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(12, 31);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(211, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "أسعار العملات اليومية";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDate.ForeColor = Color.Navy;
            lblDate.Location = new Point(50, 83);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(48, 20);
            lblDate.TabIndex = 1;
            lblDate.Text = "التاريخ";
            // 
            // cmbDates
            // 
            cmbDates.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDates.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            cmbDates.FormattingEnabled = true;
            cmbDates.Location = new Point(104, 81);
            cmbDates.Name = "cmbDates";
            cmbDates.Size = new Size(148, 27);
            cmbDates.TabIndex = 2;
            // 
            // btnImportJson
            // 
            btnImportJson.BackColor = Color.Navy;
            btnImportJson.FlatStyle = FlatStyle.Flat;
            btnImportJson.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnImportJson.ForeColor = Color.White;
            btnImportJson.Location = new Point(352, 81);
            btnImportJson.Name = "btnImportJson";
            btnImportJson.Size = new Size(168, 28);
            btnImportJson.TabIndex = 3;
            btnImportJson.Text = "استيراد JSON";
            btnImportJson.UseVisualStyleBackColor = false;
            btnImportJson.Click += btnImportJson_Click;
            // 
            // dgvRates
            // 
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRates.BackgroundColor = Color.White;
            dgvRates.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.Navy;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.5F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRates.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRates.Columns.AddRange(new DataGridViewColumn[] { colSymbol, colCurrency, colRate });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.Black;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.Navy;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRates.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRates.EnableHeadersVisualStyles = false;
            dgvRates.GridColor = Color.LightGray;
            dgvRates.Location = new Point(12, 119);
            dgvRates.Name = "dgvRates";
            dgvRates.ReadOnly = true;
            dgvRates.RowHeadersVisible = false;
            dgvRates.Size = new Size(508, 297);
            dgvRates.TabIndex = 4;
            // 
            // colSymbol
            // 
            colSymbol.HeaderText = "الرمز";
            colSymbol.Name = "colSymbol";
            colSymbol.ReadOnly = true;
            // 
            // colCurrency
            // 
            colCurrency.HeaderText = "العملة";
            colCurrency.Name = "colCurrency";
            colCurrency.ReadOnly = true;
            // 
            // colRate
            // 
            colRate.HeaderText = "لكل دولار";
            colRate.Name = "colRate";
            colRate.ReadOnly = true;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCount.ForeColor = Color.Navy;
            lblCount.Location = new Point(12, 419);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(86, 19);
            lblCount.TabIndex = 5;
            lblCount.Text = "عدد العملات:";
            // 
            // RatesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblCount);
            Controls.Add(dgvRates);
            Controls.Add(btnImportJson);
            Controls.Add(cmbDates);
            Controls.Add(lblDate);
            Controls.Add(lblTitle);
            Name = "RatesForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "Currency Converter Application";
            ((System.ComponentModel.ISupportInitialize)dgvRates).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblDate;
        private ComboBox cmbDates;
        private Button btnImportJson;
        private DataGridView dgvRates;
        private DataGridViewTextBoxColumn colSymbol;
        private DataGridViewTextBoxColumn colCurrency;
        private DataGridViewTextBoxColumn colRate;
        private Label lblCount;
    }
}