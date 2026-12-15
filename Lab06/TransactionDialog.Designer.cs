namespace ClientKhoHang
{
    partial class TransactionDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlProduct = new Panel();
            lblSku = new Label();
            lblProductName = new Label();
            lblType = new Label();
            cboType = new ComboBox();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            lblStockTitle = new Label();
            lblCurrentStock = new Label();
            pnlSummary = new Panel();
            lblPreviewTitle = new Label();
            lblStockAfter = new Label();
            lblError = new Label();
            pnlFooter = new Panel();
            btnCancel = new Button();
            btnConfirm = new Button();
            pnlHeader.SuspendLayout();
            pnlProduct.SuspendLayout();
            pnlSummary.SuspendLayout();
            pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.BackColor = Color.FromArgb(21, 41, 61);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(598, 102);
            pnlHeader.TabIndex = 0;

            // lblTitle
            lblTitle.AutoEllipsis = true;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 255, 255);
            lblTitle.Location = new Point(28, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(550, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Giao dịch kho";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;

            // lblSubtitle
            lblSubtitle.AutoEllipsis = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(187, 211, 223);
            lblSubtitle.Location = new Point(30, 59);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(542, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Nhập hàng, bán hàng hoặc điều chỉnh số lượng tồn.";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            lblSubtitle.UseMnemonic = false;

            // pnlProduct
            pnlProduct.Controls.Add(lblSku);
            pnlProduct.Controls.Add(lblProductName);
            pnlProduct.BackColor = Color.FromArgb(240, 245, 249);
            pnlProduct.Location = new Point(30, 124);
            pnlProduct.Name = "pnlProduct";
            pnlProduct.Size = new Size(538, 88);
            pnlProduct.TabIndex = 1;

            // lblSku
            lblSku.AutoEllipsis = true;
            lblSku.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSku.ForeColor = Color.FromArgb(80, 103, 122);
            lblSku.Location = new Point(16, 7);
            lblSku.Name = "lblSku";
            lblSku.Size = new Size(490, 28);
            lblSku.TabIndex = 0;
            lblSku.Text = "Mã sản phẩm  —";
            lblSku.TextAlign = ContentAlignment.MiddleLeft;
            lblSku.UseMnemonic = false;

            // lblProductName
            lblProductName.AutoEllipsis = true;
            lblProductName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblProductName.ForeColor = Color.FromArgb(21, 41, 61);
            lblProductName.Location = new Point(16, 34);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(490, 43);
            lblProductName.TabIndex = 1;
            lblProductName.Text = "Tên sản phẩm";
            lblProductName.TextAlign = ContentAlignment.MiddleLeft;
            lblProductName.UseMnemonic = false;

            // lblType
            lblType.AutoEllipsis = true;
            lblType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblType.ForeColor = Color.FromArgb(21, 41, 61);
            lblType.Location = new Point(30, 232);
            lblType.Name = "lblType";
            lblType.Size = new Size(300, 32);
            lblType.TabIndex = 2;
            lblType.Text = "Loại giao dịch";
            lblType.TextAlign = ContentAlignment.MiddleLeft;
            lblType.UseMnemonic = false;

            // cboType
            cboType.AccessibleName = "Loại giao dịch";
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.Font = new Font("Segoe UI", 11F);
            cboType.FormattingEnabled = true;
            cboType.Items.AddRange(new object[] { "Nhập hàng", "Bán hàng", "Điều chỉnh tồn" });
            cboType.Location = new Point(30, 270);
            cboType.Name = "cboType";
            cboType.Size = new Size(538, 36);
            cboType.TabIndex = 3;

            // lblQuantity
            lblQuantity.AutoEllipsis = true;
            lblQuantity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblQuantity.ForeColor = Color.FromArgb(21, 41, 61);
            lblQuantity.Location = new Point(30, 322);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(260, 32);
            lblQuantity.TabIndex = 4;
            lblQuantity.Text = "Số lượng";
            lblQuantity.TextAlign = ContentAlignment.MiddleLeft;
            lblQuantity.UseMnemonic = false;

            // nudQuantity
            nudQuantity.AccessibleName = "Số lượng";
            nudQuantity.Font = new Font("Segoe UI", 12F);
            nudQuantity.Location = new Point(30, 360);
            nudQuantity.Maximum = 2147483647M;
            nudQuantity.Minimum = 0M;
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(258, 36);
            nudQuantity.TabIndex = 5;
            nudQuantity.ThousandsSeparator = true;
            nudQuantity.Value = 1M;

            // lblStockTitle
            lblStockTitle.AutoEllipsis = true;
            lblStockTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStockTitle.ForeColor = Color.FromArgb(21, 41, 61);
            lblStockTitle.Location = new Point(312, 322);
            lblStockTitle.Name = "lblStockTitle";
            lblStockTitle.Size = new Size(250, 32);
            lblStockTitle.TabIndex = 6;
            lblStockTitle.Text = "Tồn hiện tại";
            lblStockTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblStockTitle.UseMnemonic = false;

            // lblCurrentStock
            lblCurrentStock.AutoEllipsis = true;
            lblCurrentStock.BackColor = Color.FromArgb(240, 245, 249);
            lblCurrentStock.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCurrentStock.ForeColor = Color.FromArgb(21, 41, 61);
            lblCurrentStock.Location = new Point(312, 359);
            lblCurrentStock.Name = "lblCurrentStock";
            lblCurrentStock.Size = new Size(256, 36);
            lblCurrentStock.TabIndex = 7;
            lblCurrentStock.Text = "—";
            lblCurrentStock.TextAlign = ContentAlignment.MiddleCenter;
            lblCurrentStock.UseMnemonic = false;

            // pnlSummary
            pnlSummary.Controls.Add(lblPreviewTitle);
            pnlSummary.Controls.Add(lblStockAfter);
            pnlSummary.BackColor = Color.FromArgb(220, 244, 238);
            pnlSummary.Location = new Point(30, 418);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(538, 52);
            pnlSummary.TabIndex = 8;

            // lblPreviewTitle
            lblPreviewTitle.AutoEllipsis = true;
            lblPreviewTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPreviewTitle.ForeColor = Color.FromArgb(0, 100, 88);
            lblPreviewTitle.Location = new Point(14, 4);
            lblPreviewTitle.Name = "lblPreviewTitle";
            lblPreviewTitle.Size = new Size(240, 44);
            lblPreviewTitle.TabIndex = 0;
            lblPreviewTitle.Text = "Tồn sau giao dịch";
            lblPreviewTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblPreviewTitle.UseMnemonic = false;

            // lblStockAfter
            lblStockAfter.AutoEllipsis = true;
            lblStockAfter.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStockAfter.ForeColor = Color.FromArgb(0, 100, 88);
            lblStockAfter.Location = new Point(270, 4);
            lblStockAfter.Name = "lblStockAfter";
            lblStockAfter.Size = new Size(250, 44);
            lblStockAfter.TabIndex = 1;
            lblStockAfter.Text = "—";
            lblStockAfter.TextAlign = ContentAlignment.MiddleRight;
            lblStockAfter.UseMnemonic = false;

            // lblError
            lblError.AutoEllipsis = true;
            lblError.Font = new Font("Segoe UI", 9.5F);
            lblError.ForeColor = Color.FromArgb(166, 46, 46);
            lblError.Location = new Point(30, 475);
            lblError.Name = "lblError";
            lblError.Size = new Size(538, 40);
            lblError.TabIndex = 9;
            lblError.Text = "";
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            lblError.UseMnemonic = false;

            // pnlFooter
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnConfirm);
            pnlFooter.BackColor = Color.FromArgb(240, 245, 249);
            pnlFooter.Location = new Point(0, 522);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(598, 84);
            pnlFooter.TabIndex = 10;

            // btnCancel
            btnCancel.BackColor = Color.FromArgb(255, 255, 255);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(197, 227, 235);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 238, 243);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(21, 41, 61);
            btnCancel.Location = new Point(248, 18);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(132, 48);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;

            // btnConfirm
            btnConfirm.BackColor = Color.FromArgb(0, 121, 107);
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 100, 88);
            btnConfirm.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 141, 124);
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.FromArgb(255, 255, 255);
            btnConfirm.Location = new Point(396, 18);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(172, 48);
            btnConfirm.TabIndex = 1;
            btnConfirm.Text = "Xác nhận";
            btnConfirm.UseVisualStyleBackColor = false;

            // TransactionDialog
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 255, 255);
            ClientSize = new Size(598, 606);
            Controls.Add(pnlHeader);
            Controls.Add(pnlProduct);
            Controls.Add(lblType);
            Controls.Add(cboType);
            Controls.Add(lblQuantity);
            Controls.Add(nudQuantity);
            Controls.Add(lblStockTitle);
            Controls.Add(lblCurrentStock);
            Controls.Add(pnlSummary);
            Controls.Add(lblError);
            Controls.Add(pnlFooter);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(21, 41, 61);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Name = "TransactionDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kho hàng - Giao dịch";
            pnlHeader.ResumeLayout(false);
            pnlProduct.ResumeLayout(false);
            pnlSummary.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlProduct;
        private Label lblSku;
        private Label lblProductName;
        private Label lblType;
        private ComboBox cboType;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private Label lblStockTitle;
        private Label lblCurrentStock;
        private Panel pnlSummary;
        private Label lblPreviewTitle;
        private Label lblStockAfter;
        private Label lblError;
        private Panel pnlFooter;
        private Button btnCancel;
        private Button btnConfirm;
    }
}
