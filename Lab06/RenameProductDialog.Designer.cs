namespace ClientKhoHang
{
    partial class RenameProductDialog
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
            lblNewName = new Label();
            txtNewName = new TextBox();
            lblError = new Label();
            pnlFooter = new Panel();
            btnCancel = new Button();
            btnConfirm = new Button();
            pnlHeader.SuspendLayout();
            pnlProduct.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // pnlHeader
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.BackColor = Color.FromArgb(21, 41, 61);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(600, 102);
            pnlHeader.TabIndex = 0;

            // lblTitle
            lblTitle.AutoEllipsis = true;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 255, 255);
            lblTitle.Location = new Point(28, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(552, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Đổi tên sản phẩm";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;

            // lblSubtitle
            lblSubtitle.AutoEllipsis = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(187, 211, 223);
            lblSubtitle.Location = new Point(30, 59);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(544, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Mã sản phẩm và số lượng tồn kho được giữ nguyên.";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            lblSubtitle.UseMnemonic = false;

            // pnlProduct
            pnlProduct.Controls.Add(lblSku);
            pnlProduct.Controls.Add(lblProductName);
            pnlProduct.BackColor = Color.FromArgb(240, 245, 249);
            pnlProduct.Location = new Point(30, 124);
            pnlProduct.Name = "pnlProduct";
            pnlProduct.Size = new Size(540, 88);
            pnlProduct.TabIndex = 1;

            // lblSku
            lblSku.AutoEllipsis = true;
            lblSku.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSku.ForeColor = Color.FromArgb(80, 103, 122);
            lblSku.Location = new Point(16, 7);
            lblSku.Name = "lblSku";
            lblSku.Size = new Size(492, 28);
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
            lblProductName.Size = new Size(492, 43);
            lblProductName.TabIndex = 1;
            lblProductName.Text = "Tên sản phẩm";
            lblProductName.TextAlign = ContentAlignment.MiddleLeft;
            lblProductName.UseMnemonic = false;

            // lblNewName
            lblNewName.AutoEllipsis = true;
            lblNewName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNewName.ForeColor = Color.FromArgb(21, 41, 61);
            lblNewName.Location = new Point(30, 237);
            lblNewName.Name = "lblNewName";
            lblNewName.Size = new Size(490, 32);
            lblNewName.TabIndex = 2;
            lblNewName.Text = "Tên sản phẩm mới";
            lblNewName.TextAlign = ContentAlignment.MiddleLeft;
            lblNewName.UseMnemonic = false;

            // txtNewName
            txtNewName.AccessibleName = "Nhập tên sản phẩm mới";
            txtNewName.BackColor = Color.FromArgb(255, 255, 255);
            txtNewName.BorderStyle = BorderStyle.FixedSingle;
            txtNewName.Font = new Font("Segoe UI", 11F);
            txtNewName.ForeColor = Color.FromArgb(21, 41, 61);
            txtNewName.Location = new Point(30, 278);
            txtNewName.Name = "txtNewName";
            txtNewName.PlaceholderText = "Nhập tên sản phẩm mới";
            txtNewName.Size = new Size(540, 34);
            txtNewName.TabIndex = 3;

            // lblError
            lblError.AutoEllipsis = true;
            lblError.Font = new Font("Segoe UI", 9.5F);
            lblError.ForeColor = Color.FromArgb(166, 46, 46);
            lblError.Location = new Point(30, 329);
            lblError.Name = "lblError";
            lblError.Size = new Size(540, 40);
            lblError.TabIndex = 4;
            lblError.Text = "";
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            lblError.UseMnemonic = false;

            // pnlFooter
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnConfirm);
            pnlFooter.BackColor = Color.FromArgb(240, 245, 249);
            pnlFooter.Location = new Point(0, 392);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(600, 84);
            pnlFooter.TabIndex = 5;

            // btnCancel
            btnCancel.BackColor = Color.FromArgb(255, 255, 255);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(197, 227, 235);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 238, 243);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(21, 41, 61);
            btnCancel.Location = new Point(250, 18);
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
            btnConfirm.Location = new Point(398, 18);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(172, 48);
            btnConfirm.TabIndex = 1;
            btnConfirm.Text = "Lưu tên mới";
            btnConfirm.UseVisualStyleBackColor = false;

            // RenameProductDialog
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 255, 255);
            ClientSize = new Size(600, 476);
            Controls.Add(pnlHeader);
            Controls.Add(pnlProduct);
            Controls.Add(lblNewName);
            Controls.Add(txtNewName);
            Controls.Add(lblError);
            Controls.Add(pnlFooter);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(21, 41, 61);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Name = "RenameProductDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kho hàng - Đổi tên sản phẩm";
            pnlHeader.ResumeLayout(false);
            pnlProduct.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlProduct;
        private Label lblSku;
        private Label lblProductName;
        private Label lblNewName;
        private TextBox txtNewName;
        private Label lblError;
        private Panel pnlFooter;
        private Button btnCancel;
        private Button btnConfirm;
    }
}
