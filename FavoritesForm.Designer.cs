namespace CurrencyConverter
{
    partial class FavoritesForm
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
            btnUsePair = new Button();
            btnDeletePair = new Button();
            lblHint = new Label();
            dgvFavorites = new DataGridView();
            colFrom = new DataGridViewTextBoxColumn();
            colTo = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvFavorites).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(21, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(182, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "التحويلات المفضلة";
            // 
            // btnUsePair
            // 
            btnUsePair.BackColor = Color.Navy;
            btnUsePair.FlatStyle = FlatStyle.Flat;
            btnUsePair.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUsePair.ForeColor = Color.White;
            btnUsePair.Location = new Point(28, 67);
            btnUsePair.Name = "btnUsePair";
            btnUsePair.Size = new Size(209, 31);
            btnUsePair.TabIndex = 1;
            btnUsePair.Text = "استخدام الزوج";
            btnUsePair.UseVisualStyleBackColor = false;
            btnUsePair.Click += btnUsePair_Click;
            // 
            // btnDeletePair
            // 
            btnDeletePair.BackColor = Color.Navy;
            btnDeletePair.FlatStyle = FlatStyle.Flat;
            btnDeletePair.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeletePair.ForeColor = Color.White;
            btnDeletePair.Location = new Point(243, 67);
            btnDeletePair.Name = "btnDeletePair";
            btnDeletePair.Size = new Size(175, 31);
            btnDeletePair.TabIndex = 2;
            btnDeletePair.Text = "حذف المحدد";
            btnDeletePair.UseVisualStyleBackColor = false;
            btnDeletePair.Click += btnDeletePair_Click;
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 10F);
            lblHint.ForeColor = Color.FromArgb(64, 64, 64);
            lblHint.Location = new Point(28, 370);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(260, 19);
            lblHint.TabIndex = 3;
            lblHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            // 
            // dgvFavorites
            // 
            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.AllowUserToDeleteRows = false;
            dgvFavorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFavorites.BackgroundColor = Color.White;
            dgvFavorites.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.Navy;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvFavorites.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvFavorites.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFavorites.Columns.AddRange(new DataGridViewColumn[] { colFrom, colTo });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvFavorites.DefaultCellStyle = dataGridViewCellStyle2;
            dgvFavorites.EnableHeadersVisualStyles = false;
            dgvFavorites.GridColor = Color.LightGray;
            dgvFavorites.Location = new Point(28, 122);
            dgvFavorites.Name = "dgvFavorites";
            dgvFavorites.ReadOnly = true;
            dgvFavorites.RowHeadersVisible = false;
            dgvFavorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFavorites.Size = new Size(390, 153);
            dgvFavorites.TabIndex = 4;
            dgvFavorites.CellDoubleClick += dgvFavorites_CellDoubleClick;
            // 
            // colFrom
            // 
            colFrom.HeaderText = "من عملة";
            colFrom.Name = "colFrom";
            colFrom.ReadOnly = true;
            // 
            // colTo
            // 
            colTo.HeaderText = "الى عملة";
            colTo.Name = "colTo";
            colTo.ReadOnly = true;
            // 
            // FavoritesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvFavorites);
            Controls.Add(lblHint);
            Controls.Add(btnDeletePair);
            Controls.Add(btnUsePair);
            Controls.Add(lblTitle);
            Name = "FavoritesForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "Currency Converter Application";
            ((System.ComponentModel.ISupportInitialize)dgvFavorites).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnUsePair;
        private Button btnDeletePair;
        private Label lblHint;
        private DataGridView dgvFavorites;
        private DataGridViewTextBoxColumn colFrom;
        private DataGridViewTextBoxColumn colTo;
    }
}