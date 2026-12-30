namespace CurrencyConverter
{
    partial class MainForm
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
            pnlSidebar = new Panel();
            btnHome = new Button();
            btnLogout = new Button();
            btnHistory = new Button();
            btnFavorites = new Button();
            btnConvert = new Button();
            btnRates = new Button();
            btnToggleMenu = new Button();
            pnlContent = new Panel();
            lblHomeHint = new Label();
            lblHomeSubtitle = new Label();
            lblHomeWelcome = new Label();
            lblHomeTitle = new Label();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.Navy;
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnHistory);
            pnlSidebar.Controls.Add(btnFavorites);
            pnlSidebar.Controls.Add(btnConvert);
            pnlSidebar.Controls.Add(btnRates);
            pnlSidebar.Controls.Add(btnToggleMenu);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(200, 450);
            pnlSidebar.TabIndex = 0;
            // 
            // btnHome
            // 
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI", 10.5F);
            btnHome.Location = new Point(3, 66);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(194, 35);
            btnHome.TabIndex = 6;
            btnHome.Text = "الرئيسية";
            btnHome.TextAlign = ContentAlignment.MiddleLeft;
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click;
            // 
            // btnLogout
            // 
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.5F);
            btnLogout.Location = new Point(3, 351);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(194, 35);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "تسجيل الخروج";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnHistory
            // 
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 10.5F);
            btnHistory.Location = new Point(3, 294);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(194, 35);
            btnHistory.TabIndex = 4;
            btnHistory.Text = "التحليل التاريخي";
            btnHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnFavorites
            // 
            btnFavorites.FlatStyle = FlatStyle.Flat;
            btnFavorites.Font = new Font("Segoe UI", 10.5F);
            btnFavorites.Location = new Point(3, 237);
            btnFavorites.Name = "btnFavorites";
            btnFavorites.Size = new Size(194, 35);
            btnFavorites.TabIndex = 3;
            btnFavorites.Text = "المفضلة";
            btnFavorites.TextAlign = ContentAlignment.MiddleLeft;
            btnFavorites.UseVisualStyleBackColor = true;
            btnFavorites.Click += btnFavorites_Click;
            // 
            // btnConvert
            // 
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Font = new Font("Segoe UI", 10.5F);
            btnConvert.Location = new Point(3, 180);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(194, 35);
            btnConvert.TabIndex = 2;
            btnConvert.Text = "تحويل العملات";
            btnConvert.TextAlign = ContentAlignment.MiddleLeft;
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // btnRates
            // 
            btnRates.FlatStyle = FlatStyle.Flat;
            btnRates.Font = new Font("Segoe UI", 10.5F);
            btnRates.Location = new Point(3, 123);
            btnRates.Name = "btnRates";
            btnRates.Size = new Size(194, 35);
            btnRates.TabIndex = 1;
            btnRates.Text = "اسعار العملات";
            btnRates.TextAlign = ContentAlignment.MiddleLeft;
            btnRates.UseVisualStyleBackColor = true;
            btnRates.Click += btnRates_Click;
            // 
            // btnToggleMenu
            // 
            btnToggleMenu.FlatStyle = FlatStyle.Flat;
            btnToggleMenu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnToggleMenu.Location = new Point(3, 12);
            btnToggleMenu.Name = "btnToggleMenu";
            btnToggleMenu.Size = new Size(194, 32);
            btnToggleMenu.TabIndex = 0;
            btnToggleMenu.Text = "القائمة";
            btnToggleMenu.TextAlign = ContentAlignment.MiddleLeft;
            btnToggleMenu.UseVisualStyleBackColor = true;
            btnToggleMenu.Click += btnToggleMenu_Click;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(lblHomeHint);
            pnlContent.Controls.Add(lblHomeSubtitle);
            pnlContent.Controls.Add(lblHomeWelcome);
            pnlContent.Controls.Add(lblHomeTitle);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(200, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(600, 450);
            pnlContent.TabIndex = 1;
            // 
            // lblHomeHint
            // 
            lblHomeHint.AutoSize = true;
            lblHomeHint.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHomeHint.ForeColor = Color.DimGray;
            lblHomeHint.Location = new Point(322, 210);
            lblHomeHint.Name = "lblHomeHint";
            lblHomeHint.Size = new Size(251, 21);
            lblHomeHint.TabIndex = 3;
            lblHomeHint.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            lblHomeHint.Click += lblHomeHint_Click;
            // 
            // lblHomeSubtitle
            // 
            lblHomeSubtitle.AutoSize = true;
            lblHomeSubtitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHomeSubtitle.ForeColor = Color.DimGray;
            lblHomeSubtitle.Location = new Point(239, 160);
            lblHomeSubtitle.Name = "lblHomeSubtitle";
            lblHomeSubtitle.Size = new Size(334, 21);
            lblHomeSubtitle.TabIndex = 2;
            lblHomeSubtitle.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            lblHomeSubtitle.Click += lblHomeSubtitle_Click;
            // 
            // lblHomeWelcome
            // 
            lblHomeWelcome.AutoSize = true;
            lblHomeWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHomeWelcome.ForeColor = Color.FromArgb(0, 0, 192);
            lblHomeWelcome.Location = new Point(257, 101);
            lblHomeWelcome.Name = "lblHomeWelcome";
            lblHomeWelcome.Size = new Size(316, 30);
            lblHomeWelcome.TabIndex = 1;
            lblHomeWelcome.Text = "مرحباً بك في نظام تحويل العملات";
            lblHomeWelcome.Click += lblHomeWelcome_Click;
            // 
            // lblHomeTitle
            // 
            lblHomeTitle.AutoSize = true;
            lblHomeTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHomeTitle.ForeColor = Color.Navy;
            lblHomeTitle.Location = new Point(330, 35);
            lblHomeTitle.Name = "lblHomeTitle";
            lblHomeTitle.Size = new Size(243, 37);
            lblHomeTitle.TabIndex = 0;
            lblHomeTitle.Text = "نظام تحويل العملات";
            lblHomeTitle.Click += lblHomeTitle_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            ForeColor = Color.White;
            Name = "MainForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            pnlSidebar.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Button btnToggleMenu;
        private Button btnRates;
        private Button btnHome;
        private Button btnLogout;
        private Button btnHistory;
        private Button btnFavorites;
        private Button btnConvert;
        private Panel pnlContent;
        private Label lblHomeTitle;
        private Label lblHomeHint;
        private Label lblHomeSubtitle;
        private Label lblHomeWelcome;
    }
}