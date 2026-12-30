using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class MainForm : Form
    {
        private readonly Color _normalButtonColor = Color.FromArgb(0, 0, 128);
        private readonly Color _activeButtonColor = Color.FromArgb(41, 118, 187);

        private void HighlightActiveButton(Button activeBtn)
        {
            Button[] navButtons = { btnHome, btnRates, btnConvert, btnFavorites, btnHistory };
            foreach (Button btn in navButtons)
            {
                btn.UseVisualStyleBackColor = false;
                btn.BackColor = (btn == activeBtn) ? _activeButtonColor : _normalButtonColor;
            }
        }

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
            pnlSidebar.Width = (pnlSidebar.Width == 200) ? 70 : 200;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            HighlightActiveButton(btnHome);

            foreach (Form childForm in pnlContent.Controls.OfType<Form>().ToList())
            {
                pnlContent.Controls.Remove(childForm);
                childForm.Dispose();
            }

            lblHomeTitle.Visible = true;
            lblHomeWelcome.Visible = true;
            lblHomeSubtitle.Visible = true;
            lblHomeHint.Visible = true;

            lblHomeTitle.BringToFront();
            lblHomeWelcome.BringToFront();
            lblHomeSubtitle.BringToFront();
            lblHomeHint.BringToFront();
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            HighlightActiveButton(btnRates);
            lblHomeTitle.Visible = false;
            lblHomeWelcome.Visible = false;
            lblHomeSubtitle.Visible = false;
            lblHomeHint.Visible = false;

            RatesForm ratesForm = new RatesForm();
            ratesForm.TopLevel = false;
            ratesForm.FormBorderStyle = FormBorderStyle.None;
            ratesForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(ratesForm);
            ratesForm.Show();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            HighlightActiveButton(btnConvert);
            lblHomeTitle.Visible = false;
            lblHomeWelcome.Visible = false;
            lblHomeSubtitle.Visible = false;
            lblHomeHint.Visible = false;

            ConvertForm convertForm = new ConvertForm();
            convertForm.TopLevel = false;
            convertForm.FormBorderStyle = FormBorderStyle.None;
            convertForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(convertForm);
            convertForm.Show();
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            HighlightActiveButton(btnFavorites);
            lblHomeTitle.Visible = false;
            lblHomeWelcome.Visible = false;
            lblHomeSubtitle.Visible = false;
            lblHomeHint.Visible = false;

            FavoritesForm favoritesForm = new FavoritesForm();
            favoritesForm.TopLevel = false;
            favoritesForm.FormBorderStyle = FormBorderStyle.None;
            favoritesForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(favoritesForm);
            favoritesForm.Show();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            HighlightActiveButton(btnHistory);
            lblHomeTitle.Visible = false;
            lblHomeWelcome.Visible = false;
            lblHomeSubtitle.Visible = false;
            lblHomeHint.Visible = false;

            HistoryForm historyForm = new HistoryForm();
            historyForm.TopLevel = false;
            historyForm.FormBorderStyle = FormBorderStyle.None;
            historyForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(historyForm);
            historyForm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FavoriteStore.Items.Clear();
            FavoriteStore.SelectedFrom = "";
            FavoriteStore.SelectedTo = "";

            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }

        private void lblHomeTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblHomeWelcome_Click(object sender, EventArgs e)
        {

        }

        private void lblHomeSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void lblHomeHint_Click(object sender, EventArgs e)
        {

        }
    }
}