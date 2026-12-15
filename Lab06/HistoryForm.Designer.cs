namespace ClientKhoHang
{
    partial class HistoryForm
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblCount = new Label();
            pnlList = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblFilter = new Label();
            cboFilter = new ComboBox();
            dgvHistory = new DataGridView();
            colTime = new DataGridViewTextBoxColumn();
            colSku = new DataGridViewTextBoxColumn();
            colKind = new DataGridViewTextBoxColumn();
            colDelta = new DataGridViewTextBoxColumn();
            colStockAfter = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlFooter = new Panel();
            lblEventId = new Label();
            txtEventId = new TextBox();
            btnClose = new Button();
            pnlHeader.SuspendLayout();
            pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BackColor = Color.FromArgb(21, 41, 61);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblCount);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1140, 94);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoEllipsis = true;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 255, 255);
            lblTitle.Location = new Point(28, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(700, 47);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Lịch sử giao dịch";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoEllipsis = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(187, 211, 223);
            lblSubtitle.Location = new Point(30, 54);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(800, 31);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Tra cứu phiếu nhập, bán và điều chỉnh tồn kho.";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            lblSubtitle.UseMnemonic = false;
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCount.AutoEllipsis = true;
            lblCount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCount.ForeColor = Color.FromArgb(112, 226, 199);
            lblCount.Location = new Point(909, 24);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(201, 46);
            lblCount.TabIndex = 2;
            lblCount.Text = "0 giao dịch";
            lblCount.TextAlign = ContentAlignment.MiddleRight;
            lblCount.UseMnemonic = false;
            // 
            // pnlList
            // 
            pnlList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlList.BackColor = Color.FromArgb(255, 255, 255);
            pnlList.Controls.Add(lblSearch);
            pnlList.Controls.Add(txtSearch);
            pnlList.Controls.Add(lblFilter);
            pnlList.Controls.Add(cboFilter);
            pnlList.Controls.Add(dgvHistory);
            pnlList.Location = new Point(24, 114);
            pnlList.Name = "pnlList";
            pnlList.Size = new Size(1092, 434);
            pnlList.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.AutoEllipsis = true;
            lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(21, 41, 61);
            lblSearch.Location = new Point(20, 18);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(104, 38);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Tìm kiếm";
            lblSearch.TextAlign = ContentAlignment.MiddleLeft;
            lblSearch.UseMnemonic = false;
            // 
            // txtSearch
            // 
            txtSearch.AccessibleName = "Tìm theo mã sản phẩm hoặc mã giao dịch";
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BackColor = Color.FromArgb(255, 255, 255);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.ForeColor = Color.FromArgb(21, 41, 61);
            txtSearch.Location = new Point(134, 22);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm theo mã sản phẩm hoặc mã giao dịch";
            txtSearch.Size = new Size(465, 32);
            txtSearch.TabIndex = 1;
            // 
            // lblFilter
            // 
            lblFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFilter.AutoEllipsis = true;
            lblFilter.Font = new Font("Segoe UI", 10F);
            lblFilter.ForeColor = Color.FromArgb(80, 103, 122);
            lblFilter.Location = new Point(628, 18);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(146, 38);
            lblFilter.TabIndex = 2;
            lblFilter.Text = "Trạng thái";
            lblFilter.TextAlign = ContentAlignment.MiddleRight;
            lblFilter.UseMnemonic = false;
            // 
            // cboFilter
            // 
            cboFilter.AccessibleName = "Trạng thái";
            cboFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilter.Font = new Font("Segoe UI", 10.5F);
            cboFilter.FormattingEnabled = true;
            cboFilter.Items.AddRange(new object[] { "Tất cả trạng thái", "Chờ gửi", "Đã gửi", "Lỗi" });
            cboFilter.Location = new Point(793, 21);
            cboFilter.Name = "cboFilter";
            cboFilter.Size = new Size(277, 31);
            cboFilter.TabIndex = 3;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvHistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.FromArgb(255, 255, 255);
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(240, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(80, 103, 122);
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(240, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(80, 103, 122);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvHistory.ColumnHeadersHeight = 44;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHistory.Columns.AddRange(new DataGridViewColumn[] { colTime, colSku, colKind, colDelta, colStockAfter, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(21, 41, 61);
            dataGridViewCellStyle3.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 244, 238);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(0, 100, 88);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvHistory.DefaultCellStyle = dataGridViewCellStyle3;
            dgvHistory.EnableHeadersVisualStyles = false;
            dgvHistory.GridColor = Color.FromArgb(224, 233, 239);
            dgvHistory.Location = new Point(20, 79);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowHeadersWidth = 51;
            dgvHistory.RowTemplate.Height = 48;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(1052, 334);
            dgvHistory.TabIndex = 4;
            // 
            // colTime
            // 
            colTime.FillWeight = 21F;
            colTime.HeaderText = "Thời điểm";
            colTime.MinimumWidth = 6;
            colTime.Name = "colTime";
            colTime.ReadOnly = true;
            colTime.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSku
            // 
            colSku.FillWeight = 17F;
            colSku.HeaderText = "Mã sản phẩm";
            colSku.MinimumWidth = 6;
            colSku.Name = "colSku";
            colSku.ReadOnly = true;
            colSku.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colKind
            // 
            colKind.FillWeight = 17F;
            colKind.HeaderText = "Loại phiếu";
            colKind.MinimumWidth = 6;
            colKind.Name = "colKind";
            colKind.ReadOnly = true;
            colKind.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDelta
            // 
            colDelta.FillWeight = 14F;
            colDelta.HeaderText = "Biến động";
            colDelta.MinimumWidth = 6;
            colDelta.Name = "colDelta";
            colDelta.ReadOnly = true;
            colDelta.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStockAfter
            // 
            colStockAfter.FillWeight = 12F;
            colStockAfter.HeaderText = "Tồn sau";
            colStockAfter.MinimumWidth = 6;
            colStockAfter.Name = "colStockAfter";
            colStockAfter.ReadOnly = true;
            colStockAfter.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 19F;
            colStatus.HeaderText = "Trạng thái";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlFooter
            // 
            pnlFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlFooter.BackColor = Color.FromArgb(255, 255, 255);
            pnlFooter.Controls.Add(lblEventId);
            pnlFooter.Controls.Add(txtEventId);
            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Location = new Point(24, 564);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1092, 72);
            pnlFooter.TabIndex = 2;
            // 
            // lblEventId
            // 
            lblEventId.AutoEllipsis = true;
            lblEventId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEventId.ForeColor = Color.FromArgb(80, 103, 122);
            lblEventId.Location = new Point(20, 14);
            lblEventId.Name = "lblEventId";
            lblEventId.Size = new Size(86, 44);
            lblEventId.TabIndex = 0;
            lblEventId.Text = "EventId";
            lblEventId.TextAlign = ContentAlignment.MiddleLeft;
            lblEventId.UseMnemonic = false;
            // 
            // txtEventId
            // 
            txtEventId.AccessibleName = "Chọn một dòng để xem mã giao dịch";
            txtEventId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEventId.BackColor = Color.FromArgb(255, 255, 255);
            txtEventId.BorderStyle = BorderStyle.None;
            txtEventId.Font = new Font("Segoe UI", 10.5F);
            txtEventId.ForeColor = Color.FromArgb(21, 41, 61);
            txtEventId.Location = new Point(110, 22);
            txtEventId.Name = "txtEventId";
            txtEventId.PlaceholderText = "Chọn một dòng để xem mã giao dịch";
            txtEventId.ReadOnly = true;
            txtEventId.Size = new Size(764, 24);
            txtEventId.TabIndex = 1;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(0, 121, 107);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 100, 88);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 141, 124);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(255, 255, 255);
            btnClose.Location = new Point(909, 14);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 44);
            btnClose.TabIndex = 2;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // HistoryForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1140, 656);
            Controls.Add(pnlHeader);
            Controls.Add(pnlList);
            Controls.Add(pnlFooter);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(21, 41, 61);
            MinimumSize = new Size(1105, 626);
            Name = "HistoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kho hàng - Lịch sử giao dịch";
            pnlHeader.ResumeLayout(false);
            pnlList.ResumeLayout(false);
            pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblCount;
        private Panel pnlList;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblFilter;
        private ComboBox cboFilter;
        private DataGridView dgvHistory;
        private Panel pnlFooter;
        private Label lblEventId;
        private TextBox txtEventId;
        private Button btnClose;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colSku;
        private DataGridViewTextBoxColumn colKind;
        private DataGridViewTextBoxColumn colDelta;
        private DataGridViewTextBoxColumn colStockAfter;
        private DataGridViewTextBoxColumn colStatus;
    }
}
