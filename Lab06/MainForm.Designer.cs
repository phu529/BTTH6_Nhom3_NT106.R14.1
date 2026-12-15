namespace ClientKhoHang
{
    partial class MainForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblBranch = new Label();
            lblStatus = new Label();
            btnHistory = new Button();
            btnPending = new Button();
            pnlProducts = new Panel();
            lblProducts = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            dgvProducts = new DataGridView();
            colSku = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            colPending = new DataGridViewTextBoxColumn();
            lblSelected = new Label();
            btnRename = new Button();
            btnAdjust = new Button();
            btnImport = new Button();
            btnSell = new Button();
            pnlDemo = new Panel();
            lblDemo = new Label();
            lblNote = new Label();
            btnCreate5 = new Button();
            btnCreate20 = new Button();
            pnlHeader.SuspendLayout();
            pnlProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            pnlDemo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BackColor = Color.FromArgb(21, 41, 61);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblBranch);
            pnlHeader.Controls.Add(lblStatus);
            pnlHeader.Controls.Add(btnHistory);
            pnlHeader.Controls.Add(btnPending);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1160, 80);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoEllipsis = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 255, 255);
            lblTitle.Location = new Point(26, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(210, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Quản lý kho";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;
            // 
            // lblBranch
            // 
            lblBranch.AutoEllipsis = true;
            lblBranch.Font = new Font("Segoe UI", 10.5F);
            lblBranch.ForeColor = Color.FromArgb(187, 211, 223);
            lblBranch.Location = new Point(249, 16);
            lblBranch.Name = "lblBranch";
            lblBranch.Size = new Size(270, 48);
            lblBranch.TabIndex = 1;
            lblBranch.Text = "Chi nhánh  —";
            lblBranch.TextAlign = ContentAlignment.MiddleLeft;
            lblBranch.UseMnemonic = false;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatus.AutoEllipsis = true;
            lblStatus.BackColor = Color.FromArgb(255, 229, 228);
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(166, 46, 46);
            lblStatus.Location = new Point(624, 18);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(180, 44);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "●  OFFLINE";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.UseMnemonic = false;
            // 
            // btnHistory
            // 
            btnHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHistory.BackColor = Color.FromArgb(42, 67, 89);
            btnHistory.Cursor = Cursors.Hand;
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatAppearance.MouseDownBackColor = Color.FromArgb(73, 102, 122);
            btnHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(57, 86, 108);
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHistory.ForeColor = Color.FromArgb(255, 255, 255);
            btnHistory.Location = new Point(820, 18);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(126, 44);
            btnHistory.TabIndex = 3;
            btnHistory.Text = "Lịch sử";
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnPending
            // 
            btnPending.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPending.BackColor = Color.FromArgb(255, 255, 255);
            btnPending.Cursor = Cursors.Hand;
            btnPending.FlatAppearance.BorderSize = 0;
            btnPending.FlatAppearance.MouseDownBackColor = Color.FromArgb(197, 227, 235);
            btnPending.FlatAppearance.MouseOverBackColor = Color.FromArgb(221, 238, 243);
            btnPending.FlatStyle = FlatStyle.Flat;
            btnPending.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPending.ForeColor = Color.FromArgb(21, 41, 61);
            btnPending.Location = new Point(960, 18);
            btnPending.Name = "btnPending";
            btnPending.Size = new Size(172, 44);
            btnPending.TabIndex = 4;
            btnPending.Text = "Hàng chờ (0)";
            btnPending.UseVisualStyleBackColor = false;
            btnPending.Click += btnPending_Click;
            // 
            // pnlProducts
            // 
            pnlProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlProducts.BackColor = Color.FromArgb(255, 255, 255);
            pnlProducts.Controls.Add(lblProducts);
            pnlProducts.Controls.Add(lblSearch);
            pnlProducts.Controls.Add(txtSearch);
            pnlProducts.Controls.Add(dgvProducts);
            pnlProducts.Controls.Add(lblSelected);
            pnlProducts.Controls.Add(btnRename);
            pnlProducts.Controls.Add(btnAdjust);
            pnlProducts.Controls.Add(btnImport);
            pnlProducts.Controls.Add(btnSell);
            pnlProducts.Location = new Point(26, 102);
            pnlProducts.Name = "pnlProducts";
            pnlProducts.Size = new Size(1108, 480);
            pnlProducts.TabIndex = 1;
            // 
            // lblProducts
            // 
            lblProducts.AutoEllipsis = true;
            lblProducts.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblProducts.ForeColor = Color.FromArgb(21, 41, 61);
            lblProducts.Location = new Point(22, 14);
            lblProducts.Name = "lblProducts";
            lblProducts.Size = new Size(410, 50);
            lblProducts.TabIndex = 0;
            lblProducts.Text = "Danh sách sản phẩm";
            lblProducts.TextAlign = ContentAlignment.MiddleLeft;
            lblProducts.UseMnemonic = false;
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSearch.AutoEllipsis = true;
            lblSearch.Font = new Font("Segoe UI", 10F);
            lblSearch.ForeColor = Color.FromArgb(80, 103, 122);
            lblSearch.Location = new Point(530, 16);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(128, 46);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Tìm mã / tên";
            lblSearch.TextAlign = ContentAlignment.MiddleLeft;
            lblSearch.UseMnemonic = false;
            // 
            // txtSearch
            // 
            txtSearch.AccessibleName = "Nhập mã hoặc tên sản phẩm";
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BackColor = Color.FromArgb(255, 255, 255);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.ForeColor = Color.FromArgb(21, 41, 61);
            txtSearch.Location = new Point(664, 24);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập mã hoặc tên sản phẩm";
            txtSearch.Size = new Size(420, 32);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvProducts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.FromArgb(255, 255, 255);
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(240, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(80, 103, 122);
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(240, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(80, 103, 122);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvProducts.ColumnHeadersHeight = 44;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { colSku, colName, colStock, colPending });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(21, 41, 61);
            dataGridViewCellStyle4.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(220, 244, 238);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(0, 100, 88);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvProducts.DefaultCellStyle = dataGridViewCellStyle4;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.GridColor = Color.FromArgb(224, 233, 239);
            dgvProducts.Location = new Point(24, 80);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.RowTemplate.Height = 48;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(1060, 312);
            dgvProducts.TabIndex = 3;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            // 
            // colSku
            // 
            colSku.FillWeight = 22F;
            colSku.HeaderText = "Mã sản phẩm";
            colSku.MinimumWidth = 6;
            colSku.Name = "colSku";
            colSku.ReadOnly = true;
            colSku.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colName
            // 
            colName.FillWeight = 42F;
            colName.HeaderText = "Tên sản phẩm";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStock
            // 
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            colStock.DefaultCellStyle = dataGridViewCellStyle3;
            colStock.FillWeight = 17F;
            colStock.HeaderText = "Tồn kho";
            colStock.MinimumWidth = 6;
            colStock.Name = "colStock";
            colStock.ReadOnly = true;
            colStock.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPending
            // 
            colPending.FillWeight = 19F;
            colPending.HeaderText = "Chờ gửi";
            colPending.MinimumWidth = 6;
            colPending.Name = "colPending";
            colPending.ReadOnly = true;
            colPending.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // lblSelected
            // 
            lblSelected.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSelected.AutoEllipsis = true;
            lblSelected.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelected.ForeColor = Color.FromArgb(0, 121, 107);
            lblSelected.Location = new Point(24, 407);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(320, 48);
            lblSelected.TabIndex = 4;
            lblSelected.Text = "Chưa chọn sản phẩm";
            lblSelected.TextAlign = ContentAlignment.MiddleLeft;
            lblSelected.UseMnemonic = false;
            // 
            // btnRename
            // 
            btnRename.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRename.BackColor = Color.FromArgb(241, 245, 249);
            btnRename.Cursor = Cursors.Hand;
            btnRename.FlatAppearance.BorderSize = 0;
            btnRename.FlatAppearance.MouseDownBackColor = Color.FromArgb(212, 225, 234);
            btnRename.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 235, 242);
            btnRename.FlatStyle = FlatStyle.Flat;
            btnRename.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRename.ForeColor = Color.FromArgb(21, 41, 61);
            btnRename.Location = new Point(362, 407);
            btnRename.Name = "btnRename";
            btnRename.Size = new Size(140, 48);
            btnRename.TabIndex = 5;
            btnRename.Text = "Đổi tên";
            btnRename.UseVisualStyleBackColor = false;
            // 
            // btnAdjust
            // 
            btnAdjust.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAdjust.BackColor = Color.FromArgb(241, 245, 249);
            btnAdjust.Cursor = Cursors.Hand;
            btnAdjust.FlatAppearance.BorderSize = 0;
            btnAdjust.FlatAppearance.MouseDownBackColor = Color.FromArgb(212, 225, 234);
            btnAdjust.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 235, 242);
            btnAdjust.FlatStyle = FlatStyle.Flat;
            btnAdjust.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdjust.ForeColor = Color.FromArgb(21, 41, 61);
            btnAdjust.Location = new Point(516, 407);
            btnAdjust.Name = "btnAdjust";
            btnAdjust.Size = new Size(194, 48);
            btnAdjust.TabIndex = 6;
            btnAdjust.Text = "Điều chỉnh tồn";
            btnAdjust.UseVisualStyleBackColor = false;
            // 
            // btnImport
            // 
            btnImport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnImport.BackColor = Color.FromArgb(220, 244, 238);
            btnImport.Cursor = Cursors.Hand;
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.FlatAppearance.MouseDownBackColor = Color.FromArgb(176, 229, 216);
            btnImport.FlatAppearance.MouseOverBackColor = Color.FromArgb(197, 235, 226);
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnImport.ForeColor = Color.FromArgb(0, 100, 88);
            btnImport.Location = new Point(724, 407);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(174, 48);
            btnImport.TabIndex = 7;
            btnImport.Text = "Nhập hàng";
            btnImport.UseVisualStyleBackColor = false;
            // 
            // btnSell
            // 
            btnSell.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSell.BackColor = Color.FromArgb(0, 121, 107);
            btnSell.Cursor = Cursors.Hand;
            btnSell.FlatAppearance.BorderSize = 0;
            btnSell.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 100, 88);
            btnSell.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 141, 124);
            btnSell.FlatStyle = FlatStyle.Flat;
            btnSell.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSell.ForeColor = Color.FromArgb(255, 255, 255);
            btnSell.Location = new Point(912, 407);
            btnSell.Name = "btnSell";
            btnSell.Size = new Size(172, 48);
            btnSell.TabIndex = 8;
            btnSell.Text = "Bán hàng";
            btnSell.UseVisualStyleBackColor = false;
            // 
            // pnlDemo
            // 
            pnlDemo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlDemo.BackColor = Color.FromArgb(255, 255, 255);
            pnlDemo.Controls.Add(lblDemo);
            pnlDemo.Controls.Add(lblNote);
            pnlDemo.Controls.Add(btnCreate5);
            pnlDemo.Controls.Add(btnCreate20);
            pnlDemo.Location = new Point(26, 602);
            pnlDemo.Name = "pnlDemo";
            pnlDemo.Size = new Size(1108, 74);
            pnlDemo.TabIndex = 2;
            // 
            // lblDemo
            // 
            lblDemo.AutoEllipsis = true;
            lblDemo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDemo.ForeColor = Color.FromArgb(21, 41, 61);
            lblDemo.Location = new Point(24, 12);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(205, 50);
            lblDemo.TabIndex = 0;
            lblDemo.Text = "Tạo phiếu bán thử";
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            lblDemo.UseMnemonic = false;
            // 
            // lblNote
            // 
            lblNote.AutoEllipsis = true;
            lblNote.Font = new Font("Segoe UI", 10F);
            lblNote.ForeColor = Color.FromArgb(80, 103, 122);
            lblNote.Location = new Point(247, 12);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(435, 50);
            lblNote.TabIndex = 1;
            lblNote.Text = "Mỗi phiếu xuất 1 sản phẩm đang chọn.";
            lblNote.TextAlign = ContentAlignment.MiddleLeft;
            lblNote.UseMnemonic = false;
            // 
            // btnCreate5
            // 
            btnCreate5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreate5.BackColor = Color.FromArgb(241, 245, 249);
            btnCreate5.Cursor = Cursors.Hand;
            btnCreate5.FlatAppearance.BorderSize = 0;
            btnCreate5.FlatAppearance.MouseDownBackColor = Color.FromArgb(212, 225, 234);
            btnCreate5.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 235, 242);
            btnCreate5.FlatStyle = FlatStyle.Flat;
            btnCreate5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCreate5.ForeColor = Color.FromArgb(21, 41, 61);
            btnCreate5.Location = new Point(710, 15);
            btnCreate5.Name = "btnCreate5";
            btnCreate5.Size = new Size(174, 44);
            btnCreate5.TabIndex = 2;
            btnCreate5.Text = "5 phiếu  ·  D7";
            btnCreate5.UseVisualStyleBackColor = false;
            // 
            // btnCreate20
            // 
            btnCreate20.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreate20.BackColor = Color.FromArgb(241, 245, 249);
            btnCreate20.Cursor = Cursors.Hand;
            btnCreate20.FlatAppearance.BorderSize = 0;
            btnCreate20.FlatAppearance.MouseDownBackColor = Color.FromArgb(212, 225, 234);
            btnCreate20.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 235, 242);
            btnCreate20.FlatStyle = FlatStyle.Flat;
            btnCreate20.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCreate20.ForeColor = Color.FromArgb(21, 41, 61);
            btnCreate20.Location = new Point(900, 15);
            btnCreate20.Name = "btnCreate20";
            btnCreate20.Size = new Size(184, 44);
            btnCreate20.TabIndex = 3;
            btnCreate20.Text = "20 phiếu  ·  D5";
            btnCreate20.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1160, 696);
            Controls.Add(pnlHeader);
            Controls.Add(pnlProducts);
            Controls.Add(pnlDemo);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(21, 41, 61);
            MinimumSize = new Size(1125, 666);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kho hàng - Quản lý kho";
            Load += MainForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlProducts.ResumeLayout(false);
            pnlProducts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            pnlDemo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblBranch;
        private Label lblStatus;
        private Button btnHistory;
        private Button btnPending;
        private Panel pnlProducts;
        private Label lblProducts;
        private Label lblSearch;
        private TextBox txtSearch;
        private DataGridView dgvProducts;
        private Label lblSelected;
        private Button btnRename;
        private Button btnAdjust;
        private Button btnImport;
        private Button btnSell;
        private Panel pnlDemo;
        private Label lblDemo;
        private Label lblNote;
        private Button btnCreate5;
        private Button btnCreate20;
        private DataGridViewTextBoxColumn colSku;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colStock;
        private DataGridViewTextBoxColumn colPending;
    }
}
