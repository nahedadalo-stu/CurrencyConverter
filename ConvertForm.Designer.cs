namespace CurrencyConverter
{
    partial class ConvertForm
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
            lblTitle = new Label();
            lblLatestDate = new Label();
            lblFrom = new Label();
            cmbFrom = new ComboBox();
            lblAmount = new Label();
            txtAmount = new TextBox();
            btnSwap = new Button();
            lblTo = new Label();
            cmbTo = new ComboBox();
            lblResultLabel = new Label();
            txtResult = new TextBox();
            btnFavorite = new Button();
            btnConvert = new Button();
            lblRateInfo = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(32, 39);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(146, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "تحويل العملات";
            // 
            // lblLatestDate
            // 
            lblLatestDate.AutoSize = true;
            lblLatestDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLatestDate.ForeColor = Color.DimGray;
            lblLatestDate.Location = new Point(32, 75);
            lblLatestDate.Name = "lblLatestDate";
            lblLatestDate.Size = new Size(206, 19);
            lblLatestDate.TabIndex = 1;
            lblLatestDate.Text = "أحدث تاريخ للأسعار: 2026-12-05";
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblFrom.ForeColor = Color.Black;
            lblFrom.Location = new Point(120, 108);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(58, 19);
            lblFrom.TabIndex = 2;
            lblFrom.Text = "من عملة";
            // 
            // cmbFrom
            // 
            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFrom.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            cmbFrom.FormattingEnabled = true;
            cmbFrom.Location = new Point(184, 105);
            cmbFrom.Name = "cmbFrom";
            cmbFrom.Size = new Size(169, 27);
            cmbFrom.TabIndex = 3;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblAmount.ForeColor = Color.Black;
            lblAmount.Location = new Point(134, 156);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(44, 19);
            lblAmount.TabIndex = 4;
            lblAmount.Text = "المبلغ";
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            txtAmount.Location = new Point(184, 153);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(169, 26);
            txtAmount.TabIndex = 5;
            // 
            // btnSwap
            // 
            btnSwap.BackColor = Color.Navy;
            btnSwap.FlatStyle = FlatStyle.Flat;
            btnSwap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSwap.ForeColor = Color.White;
            btnSwap.Location = new Point(184, 197);
            btnSwap.Name = "btnSwap";
            btnSwap.Size = new Size(169, 30);
            btnSwap.TabIndex = 6;
            btnSwap.Text = "تبديل العملات";
            btnSwap.UseVisualStyleBackColor = false;
            btnSwap.Click += btnSwap_Click;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTo.ForeColor = Color.Black;
            lblTo.Location = new Point(116, 244);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(62, 19);
            lblTo.TabIndex = 7;
            lblTo.Text = "الى عملة";
            // 
            // cmbTo
            // 
            cmbTo.FormattingEnabled = true;
            cmbTo.Location = new Point(184, 244);
            cmbTo.Name = "cmbTo";
            cmbTo.Size = new Size(169, 23);
            cmbTo.TabIndex = 8;
            // 
            // lblResultLabel
            // 
            lblResultLabel.AutoSize = true;
            lblResultLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblResultLabel.ForeColor = Color.Black;
            lblResultLabel.Location = new Point(62, 286);
            lblResultLabel.Name = "lblResultLabel";
            lblResultLabel.Size = new Size(116, 19);
            lblResultLabel.TabIndex = 9;
            lblResultLabel.Text = "المبلغ بعد التحويل";
            // 
            // txtResult
            // 
            txtResult.Location = new Point(184, 286);
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(169, 23);
            txtResult.TabIndex = 10;
            // 
            // btnFavorite
            // 
            btnFavorite.BackColor = Color.Navy;
            btnFavorite.FlatStyle = FlatStyle.Flat;
            btnFavorite.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFavorite.ForeColor = Color.White;
            btnFavorite.Location = new Point(116, 325);
            btnFavorite.Name = "btnFavorite";
            btnFavorite.Size = new Size(142, 31);
            btnFavorite.TabIndex = 11;
            btnFavorite.Text = "اضافة الى المفضلة";
            btnFavorite.UseVisualStyleBackColor = false;
            btnFavorite.Click += btnFavorite_Click;
            // 
            // btnConvert
            // 
            btnConvert.BackColor = Color.Navy;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConvert.ForeColor = Color.White;
            btnConvert.Location = new Point(264, 325);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(89, 31);
            btnConvert.TabIndex = 12;
            btnConvert.Text = "تحويل";
            btnConvert.UseVisualStyleBackColor = false;
            btnConvert.Click += btnConvert_Click;
            // 
            // lblRateInfo
            // 
            lblRateInfo.AutoSize = true;
            lblRateInfo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblRateInfo.ForeColor = Color.Black;
            lblRateInfo.Location = new Point(171, 372);
            lblRateInfo.Name = "lblRateInfo";
            lblRateInfo.Size = new Size(150, 19);
            lblRateInfo.TabIndex = 13;
            lblRateInfo.Text = " 1USD = 3.283900 ILS";
            // 
            // ConvertForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblRateInfo);
            Controls.Add(btnConvert);
            Controls.Add(btnFavorite);
            Controls.Add(txtResult);
            Controls.Add(lblResultLabel);
            Controls.Add(cmbTo);
            Controls.Add(lblTo);
            Controls.Add(btnSwap);
            Controls.Add(txtAmount);
            Controls.Add(lblAmount);
            Controls.Add(cmbFrom);
            Controls.Add(lblFrom);
            Controls.Add(lblLatestDate);
            Controls.Add(lblTitle);
            Name = "ConvertForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "Currency Converter Application";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblLatestDate;
        private Label lblFrom;
        private ComboBox cmbFrom;
        private Label lblAmount;
        private TextBox txtAmount;
        private Button btnSwap;
        private Label lblTo;
        private ComboBox cmbTo;
        private Label lblResultLabel;
        private TextBox txtResult;
        private Button btnFavorite;
        private Button btnConvert;
        private Label lblRateInfo;
    }
}