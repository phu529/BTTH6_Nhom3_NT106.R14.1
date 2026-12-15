namespace ClientKhoHang
{
    partial class ConflictDialog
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
            lblSku = new Label();
            lblOriginalName = new Label();
            lblPrompt = new Label();
            pnlChoices = new Panel();
            rdoLocal = new RadioButton();
            lblLocalName = new Label();
            pnlDivider = new Panel();
            rdoServer = new RadioButton();
            lblServerName = new Label();
            lblError = new Label();
            pnlFooter = new Panel();
            btnCancel = new Button();
            btnConfirm = new Button();
            pnlHeader.SuspendLayout();
            pnlChoices.SuspendLayout();
            pnlDivider.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // pnlHeader
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.BackColor = Color.FromArgb(21, 41, 61);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(690, 102);
            pnlHeader.TabIndex = 0;

            // lblTitle
            lblTitle.AutoEllipsis = true;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 255, 255);
            lblTitle.Location = new Point(28, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(642, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Xung đột tên sản phẩm";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;

            // lblSubtitle
            lblSubtitle.AutoEllipsis = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(187, 211, 223);
            lblSubtitle.Location = new Point(30, 59);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(634, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Tên sản phẩm đã thay đổi ở cả máy này và máy chủ.";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            lblSubtitle.UseMnemonic = false;

            // lblSku
            lblSku.AutoEllipsis = true;
            lblSku.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSku.ForeColor = Color.FromArgb(80, 103, 122);
            lblSku.Location = new Point(30, 122);
            lblSku.Name = "lblSku";
            lblSku.Size = new Size(630, 32);
            lblSku.TabIndex = 1;
            lblSku.Text = "Mã sản phẩm  —";
            lblSku.TextAlign = ContentAlignment.MiddleLeft;
            lblSku.UseMnemonic = false;

            // lblOriginalName
            lblOriginalName.AutoEllipsis = true;
            lblOriginalName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOriginalName.ForeColor = Color.FromArgb(21, 41, 61);
            lblOriginalName.Location = new Point(30, 158);
            lblOriginalName.Name = "lblOriginalName";
            lblOriginalName.Size = new Size(630, 54);
            lblOriginalName.TabIndex = 2;
            lblOriginalName.Text = "Tên ban đầu  —";
            lblOriginalName.TextAlign = ContentAlignment.MiddleLeft;
            lblOriginalName.UseMnemonic = false;

            // lblPrompt
            lblPrompt.AutoEllipsis = true;
            lblPrompt.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPrompt.ForeColor = Color.FromArgb(21, 41, 61);
            lblPrompt.Location = new Point(30, 224);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(630, 40);
            lblPrompt.TabIndex = 3;
            lblPrompt.Text = "Chọn tên muốn giữ khi đồng bộ";
            lblPrompt.TextAlign = ContentAlignment.MiddleLeft;
            lblPrompt.UseMnemonic = false;

            // pnlChoices
            pnlChoices.Controls.Add(rdoLocal);
            pnlChoices.Controls.Add(lblLocalName);
            pnlChoices.Controls.Add(pnlDivider);
            pnlChoices.Controls.Add(rdoServer);
            pnlChoices.Controls.Add(lblServerName);
            pnlChoices.BackColor = Color.FromArgb(240, 245, 249);
            pnlChoices.Location = new Point(30, 278);
            pnlChoices.Name = "pnlChoices";
            pnlChoices.Size = new Size(630, 200);
            pnlChoices.TabIndex = 4;

            // rdoLocal
            rdoLocal.AutoCheck = true;
            rdoLocal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            rdoLocal.ForeColor = Color.FromArgb(21, 41, 61);
            rdoLocal.Location = new Point(18, 9);
            rdoLocal.Name = "rdoLocal";
            rdoLocal.Size = new Size(592, 38);
            rdoLocal.TabIndex = 0;
            rdoLocal.Text = "Giữ tên trên máy này";

            // lblLocalName
            lblLocalName.AutoEllipsis = true;
            lblLocalName.Font = new Font("Segoe UI", 10.5F);
            lblLocalName.ForeColor = Color.FromArgb(80, 103, 122);
            lblLocalName.Location = new Point(46, 46);
            lblLocalName.Name = "lblLocalName";
            lblLocalName.Size = new Size(560, 48);
            lblLocalName.TabIndex = 1;
            lblLocalName.Text = "—";
            lblLocalName.TextAlign = ContentAlignment.TopLeft;
            lblLocalName.UseMnemonic = false;

            // pnlDivider
            pnlDivider.BackColor = Color.FromArgb(224, 233, 239);
            pnlDivider.Location = new Point(18, 98);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(594, 1);
            pnlDivider.TabIndex = 2;

            // rdoServer
            rdoServer.AutoCheck = true;
            rdoServer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            rdoServer.ForeColor = Color.FromArgb(21, 41, 61);
            rdoServer.Location = new Point(18, 108);
            rdoServer.Name = "rdoServer";
            rdoServer.Size = new Size(592, 38);
            rdoServer.TabIndex = 3;
            rdoServer.Text = "Giữ tên trên máy chủ";

            // lblServerName
            lblServerName.AutoEllipsis = true;
            lblServerName.Font = new Font("Segoe UI", 10.5F);
            lblServerName.ForeColor = Color.FromArgb(80, 103, 122);
            lblServerName.Location = new Point(46, 145);
            lblServerName.Name = "lblServerName";
            lblServerName.Size = new Size(560, 48);
            lblServerName.TabIndex = 4;
            lblServerName.Text = "—";
            lblServerName.TextAlign = ContentAlignment.TopLeft;
            lblServerName.UseMnemonic = false;

            // lblError
            lblError.AutoEllipsis = true;
            lblError.Font = new Font("Segoe UI", 9.5F);
            lblError.ForeColor = Color.FromArgb(166, 46, 46);
            lblError.Location = new Point(30, 478);
            lblError.Name = "lblError";
            lblError.Size = new Size(630, 40);
            lblError.TabIndex = 5;
            lblError.Text = "";
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            lblError.UseMnemonic = false;

            // pnlFooter
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnConfirm);
            pnlFooter.BackColor = Color.FromArgb(240, 245, 249);
            pnlFooter.Location = new Point(0, 516);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(690, 84);
            pnlFooter.TabIndex = 6;

            // btnCancel
            btnCancel.BackColor = Color.FromArgb(255, 255, 255);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(197, 227, 235);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 238, 243);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(21, 41, 61);
            btnCancel.Location = new Point(340, 18);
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
            btnConfirm.Location = new Point(488, 18);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(172, 48);
            btnConfirm.TabIndex = 1;
            btnConfirm.Text = "Xác nhận";
            btnConfirm.UseVisualStyleBackColor = false;

            // ConflictDialog
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 255, 255);
            ClientSize = new Size(690, 600);
            Controls.Add(pnlHeader);
            Controls.Add(lblSku);
            Controls.Add(lblOriginalName);
            Controls.Add(lblPrompt);
            Controls.Add(pnlChoices);
            Controls.Add(lblError);
            Controls.Add(pnlFooter);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(21, 41, 61);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Name = "ConflictDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kho hàng - Xung đột tên sản phẩm";
            pnlHeader.ResumeLayout(false);
            pnlChoices.ResumeLayout(false);
            pnlDivider.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblSku;
        private Label lblOriginalName;
        private Label lblPrompt;
        private Panel pnlChoices;
        private RadioButton rdoLocal;
        private Label lblLocalName;
        private Panel pnlDivider;
        private RadioButton rdoServer;
        private Label lblServerName;
        private Label lblError;
        private Panel pnlFooter;
        private Button btnCancel;
        private Button btnConfirm;
    }
}
