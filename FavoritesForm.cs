using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class FavoritesForm : Form
    {
        public FavoritesForm()
        {
            InitializeComponent();
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            dgvFavorites.Rows.Clear();

            foreach (CurrencyPair pair in FavoriteStore.Items)
            {
                int rowIndex = dgvFavorites.Rows.Add(pair.FromCurrency, pair.ToCurrency);
                dgvFavorites.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
                dgvFavorites.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void UseSelectedPair()
        {
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار زوج عملات أولاً.");
                return;
            }

            string fromCur = dgvFavorites.CurrentRow.Cells[0].Value?.ToString();
            string toCur = dgvFavorites.CurrentRow.Cells[1].Value?.ToString();

            if (!string.IsNullOrEmpty(fromCur) && !string.IsNullOrEmpty(toCur))
            {
                FavoriteStore.SelectedFrom = fromCur;
                FavoriteStore.SelectedTo = toCur;
                MessageBox.Show("تم تحديد الزوج: " + fromCur + " إلى " + toCur);
            }
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void btnDeletePair_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار صف لحذفه.");
                return;
            }

            int index = dgvFavorites.CurrentRow.Index;
            if (index >= 0 && index < FavoriteStore.Items.Count)
            {
                FavoriteStore.Items.RemoveAt(index);
                LoadFavorites();
            }
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvFavorites.CurrentCell = dgvFavorites.Rows[e.RowIndex].Cells[0];
                UseSelectedPair();
            }
        }
    }

    public class CurrencyPair
    {
        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }
    }

    public static class FavoriteStore
    {
        public static List<CurrencyPair> Items { get; } = new List<CurrencyPair>
        {
            new CurrencyPair { FromCurrency = "USD", ToCurrency = "ILS" },
            new CurrencyPair { FromCurrency = "USD", ToCurrency = "JOD" },
            new CurrencyPair { FromCurrency = "ILS", ToCurrency = "EGP" }
        };

        public static string SelectedFrom { get; set; } = "";
        public static string SelectedTo { get; set; } = "";
    }
}