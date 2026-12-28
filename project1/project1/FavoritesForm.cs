using System;
using System.Windows.Forms;

namespace project1
{
    public partial class FavoritesForm : Form
    {
        private readonly Action<string, string> _useCallback;

        public FavoritesForm(Action<string, string> useCallback)
        {
            InitializeComponent();
            _useCallback = useCallback;

            btnUse.Click += (s, e) => UseSelected();
            btnDelete.Click += BtnDelete_Click;
            dgvFavorites.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) UseSelected();   // تجاهل رؤوس الأعمدة
            };

            FillTable();
        }

        private void FillTable()
        {
            dgvFavorites.Rows.Clear();
            foreach (var pair in RateStore.Favorites)
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
        }

        private void UseSelected()
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختر زوجًا أولًا", "تنبيه");
                return;
            }
            var pair = RateStore.Favorites[dgvFavorites.SelectedRows[0].Index];
            _useCallback(pair.Item1, pair.Item2);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختر زوجًا أولًا", "تنبيه");
                return;
            }
            RateStore.Favorites.RemoveAt(dgvFavorites.SelectedRows[0].Index);
            FillTable();
        }
    }
}