using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClientKhoHang
{
    private readonly List<(string Sku, string Name, int Stock, int Pending)> products = new()
    {
        ("SKU-100", "Bút bi", 50, 0),
        ("SKU-101", "Vở kẻ ngang", 32, 0),
        ("SKU-102", "Bút chì 2B", 18, 0),
        ("SKU-103", "Thước kẻ", 12, 0)
    };

    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            using var form = new HistoryForm();
            form.ShowDialog(this);
        }

        private void btnPending_Click(object sender, EventArgs e)
        {
            using var form = new PendingQueueForm();
            form.ShowDialog(this);
        }

        private void DisplayProducts()
        {
            string keyword = txtSearch.Text.Trim();
            dgvProducts.Rows.Clear();
            foreach (var p in products)
            {
                if (p.Sku.Contains(keyword, StringComparison.OrdinalIgnoreCase) || p.Name.Contains(keyword, StringComparison.CurrentCultureIgnoreCase))
                    dgvProducts.Rows.Add(
                        p.Sku,
                        p.Name,
                        p.Stock,
                        p.Pending
                    );
            }

            if (dgvProducts.Rows.Count > 0)
                dgvProducts.CurrentCell = dgvProducts.Rows[0].Cells[0];
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            bool hasProduct = dgvProducts.SelectedRows.Count > 0;

            btnSell.Enabled = hasProduct;
            btnImport.Enabled = hasProduct;
            btnAdjust.Enabled = hasProduct;
            btnRename.Enabled = hasProduct;
            btnCreate5.Enabled = hasProduct;
            btnCreate20.Enabled = hasProduct;

            if (!hasProduct)
            {
                lblSelected.Text = "Chưa chọn sản phẩm";
                return;
            }
            var row = dgvProducts.SelectedRows[0];
            lblSelected.Text = $"Đang chọn: {row.Cells[colSku.Index].Value}";
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelection();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DisplayProducts();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            DisplayProducts();
        }
    }
}
