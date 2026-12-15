using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using KhoHang.Client.Core;

namespace Client
{
    public partial class Form1 : Form
    {
        private OfflineKhoGateway? _gateway;

        // Controls
        private readonly TextBox _txtIp = new() { Text = "127.0.0.1", Width = 165, Font = new Font("Segoe UI", 11.5f) };
        private readonly TextBox _txtPort = new() { Text = "9000", Width = 75, Font = new Font("Segoe UI", 11.5f) };
        private readonly TextBox _txtBranch = new() { Text = "A", Width = 65, Font = new Font("Segoe UI", 11.5f, FontStyle.Bold) };
        private readonly Button _btnConnect = new()
        {
            Text = "Kết nối",
            Width = 115,
            Height = 36,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.RoyalBlue,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };

        private readonly Label _lblStatus = new()
        {
            Text = "CHƯA KẾT NỐI",
            AutoSize = false,
            Width = 175,
            Height = 40,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.DimGray,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold)
        };

        private readonly Label _lblPending = new()
        {
            Text = "Hàng chờ: 0",
            AutoSize = true,
            Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
            ForeColor = Color.DarkBlue
        };

        private readonly DataGridView _dgvProducts = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 44
        };

        private readonly TextBox _txtSku = new() { Text = "SKU-100", Width = 120, ReadOnly = true, Font = new Font("Segoe UI", 11.5f, FontStyle.Bold) };
        private readonly NumericUpDown _nudQty = new() { Minimum = 1, Maximum = 10000, Value = 1, Width = 90, Font = new Font("Segoe UI", 11.5f) };

        private readonly Button _btnSell = new()
        {
            Text = "Bán hàng (Xuất)",
            Width = 165,
            Height = 40,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.IndianRed,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };

        private readonly Button _btnImport = new()
        {
            Text = "Nhập hàng",
            Width = 135,
            Height = 40,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.SeaGreen,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };

        private readonly Button _btnBatch20 = new()
        {
            Text = "Xuất 20 phiếu (D5)",
            Width = 185,
            Height = 40,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.DarkOrange,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };

        private readonly TextBox _txtNewName = new()
        {
            Width = 340,
            PlaceholderText = "Nhập tên mặt hàng mới...",
            Font = new Font("Segoe UI", 11.5f)
        };

        private readonly Button _btnRename = new()
        {
            Text = "Đổi tên (D4)",
            Width = 140,
            Height = 38,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };

        private int _selectedVersion = 1;

        public Form1()
        {
            Text = "Quản lý Kho Chi nhánh (Offline-First)";
            Size = new Size(1100, 680);
            MinimumSize = new Size(960, 580);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 11f);
            BackColor = Color.White;

            BuildLayout();
            WireEvents();
        }

        private void BuildLayout()
        {
            _btnConnect.FlatAppearance.BorderSize = 0;
            _btnSell.FlatAppearance.BorderSize = 0;
            _btnImport.FlatAppearance.BorderSize = 0;
            _btnBatch20.FlatAppearance.BorderSize = 0;
            _btnRename.FlatAppearance.BorderSize = 0;

            // Thanh trên: Kết nối + Trạng thái + Hàng chờ
            var topPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 68,
                Padding = new Padding(16, 14, 16, 10),
                BackColor = Color.FromArgb(242, 245, 250)
            };

            topPanel.Controls.Add(new Label { Text = "IP Server:", AutoSize = true, Margin = new Padding(0, 8, 4, 0) });
            topPanel.Controls.Add(_txtIp);
            topPanel.Controls.Add(new Label { Text = "Port:", AutoSize = true, Margin = new Padding(12, 8, 4, 0) });
            topPanel.Controls.Add(_txtPort);
            topPanel.Controls.Add(new Label { Text = "Chi nhánh:", AutoSize = true, Margin = new Padding(12, 8, 4, 0) });
            topPanel.Controls.Add(_txtBranch);

            _txtIp.Margin = new Padding(0, 4, 0, 0);
            _txtPort.Margin = new Padding(0, 4, 0, 0);
            _txtBranch.Margin = new Padding(0, 4, 10, 0);
            _btnConnect.Margin = new Padding(4, 2, 16, 0);
            _lblStatus.Margin = new Padding(8, 0, 14, 0);
            _lblPending.Margin = new Padding(6, 8, 0, 0);

            topPanel.Controls.Add(_btnConnect);
            topPanel.Controls.Add(_lblStatus);
            topPanel.Controls.Add(_lblPending);

            // Bảng giữa: Danh sách sản phẩm cỡ chữ lớn, dễ nhìn
            _dgvProducts.RowTemplate.Height = 42;
            _dgvProducts.DefaultCellStyle.Font = new Font("Segoe UI", 12f);
            _dgvProducts.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            _dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 232, 252);
            _dgvProducts.DefaultCellStyle.SelectionForeColor = Color.Black;
            _dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 253);

            _dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            _dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(36, 58, 94);
            _dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dgvProducts.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 4, 8, 4);

            var colStock = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Stock",
                HeaderText = "Tồn kho",
                FillWeight = 20
            };
            colStock.DefaultCellStyle.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            colStock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colVersion = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Version",
                HeaderText = "Version",
                FillWeight = 15
            };
            colVersion.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            _dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SKU", HeaderText = "Mã SKU", FillWeight = 20 });
            _dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Tên mặt hàng", FillWeight = 45 });
            _dgvProducts.Columns.Add(colStock);
            _dgvProducts.Columns.Add(colVersion);
            _dgvProducts.AutoGenerateColumns = false;

            // Thanh dưới: Thao tác Bán / Nhập / Đổi tên rộng rãi
            var bottomPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 126,
                Padding = new Padding(16, 14, 16, 12),
                BackColor = Color.FromArgb(242, 245, 250)
            };

            bottomPanel.Controls.Add(new Label { Text = "SKU:", AutoSize = true, Margin = new Padding(0, 10, 4, 0) });
            _txtSku.Margin = new Padding(0, 6, 12, 0);
            bottomPanel.Controls.Add(_txtSku);

            bottomPanel.Controls.Add(new Label { Text = "Số lượng:", AutoSize = true, Margin = new Padding(0, 10, 4, 0) });
            _nudQty.Margin = new Padding(0, 6, 14, 0);
            bottomPanel.Controls.Add(_nudQty);

            _btnSell.Margin = new Padding(0, 2, 10, 8);
            _btnImport.Margin = new Padding(0, 2, 10, 8);
            _btnBatch20.Margin = new Padding(0, 2, 10, 8);
            bottomPanel.Controls.Add(_btnSell);
            bottomPanel.Controls.Add(_btnImport);
            bottomPanel.Controls.Add(_btnBatch20);

            bottomPanel.SetFlowBreak(_btnBatch20, true);

            bottomPanel.Controls.Add(new Label { Text = "Tên mới:", AutoSize = true, Margin = new Padding(0, 10, 4, 0) });
            _txtNewName.Margin = new Padding(4, 6, 10, 0);
            _btnRename.Margin = new Padding(0, 3, 0, 0);
            bottomPanel.Controls.Add(_txtNewName);
            bottomPanel.Controls.Add(_btnRename);

            Controls.Add(_dgvProducts);
            Controls.Add(bottomPanel);
            Controls.Add(topPanel);
        }

        private void WireEvents()
        {
            _btnConnect.Click += async (_, _) => await StartGatewayAsync();

            _dgvProducts.SelectionChanged += (_, _) =>
            {
                if (_dgvProducts.CurrentRow?.DataBoundItem is LocalProduct p)
                {
                    _txtSku.Text = p.SKU;
                    _selectedVersion = p.Version;
                }
            };

            _btnSell.Click += async (_, _) =>
            {
                if (_gateway == null) return;
                await _gateway.BanHangAsync(_txtSku.Text, (int)_nudQty.Value, _selectedVersion);
                await ReloadGridAsync();
            };

            _btnImport.Click += async (_, _) =>
            {
                if (_gateway == null) return;
                await _gateway.NhapHangAsync(_txtSku.Text, (int)_nudQty.Value, _selectedVersion);
                await ReloadGridAsync();
            };

            _btnBatch20.Click += async (_, _) =>
            {
                if (_gateway == null) return;
                for (int i = 0; i < 20; i++)
                {
                    await _gateway.BanHangAsync(_txtSku.Text, 1, _selectedVersion);
                }
                await ReloadGridAsync();
            };

            _btnRename.Click += async (_, _) =>
            {
                if (_gateway == null) return;
                string newName = _txtNewName.Text.Trim();
                if (string.IsNullOrEmpty(newName)) return;

                await _gateway.DoiTenHangAsync(_txtSku.Text, newName, _selectedVersion);
                await ReloadGridAsync();
            };

            FormClosing += (_, _) => _gateway?.Dispose();
        }

        private async Task StartGatewayAsync()
        {
            if (!int.TryParse(_txtPort.Text.Trim(), out int port))
            {
                MessageBox.Show("Port không hợp lệ.");
                return;
            }

            string branch = _txtBranch.Text.Trim();
            if (string.IsNullOrEmpty(branch))
            {
                MessageBox.Show("Vui lòng nhập mã chi nhánh (ví dụ A, B, C).");
                return;
            }

            _gateway?.Dispose();
            _gateway = new OfflineKhoGateway(_txtIp.Text.Trim(), port, branch);

            _gateway.OnNetworkStatusChanged += isOnline => BeginInvoke(() =>
            {
                _lblStatus.Text = isOnline ? "ONLINE" : "OFFLINE";
                _lblStatus.BackColor = isOnline ? Color.SeaGreen : Color.Crimson;
            });

            _gateway.OnPendingQueueChanged += count => BeginInvoke(() =>
            {
                _lblPending.Text = $"Hàng chờ: {count}";
                _lblPending.ForeColor = count > 0 ? Color.DarkOrange : Color.DarkBlue;
            });

            _gateway.OnInventoryReloadNeeded += () => BeginInvoke(async () => await ReloadGridAsync());

            _gateway.OnConflictDetected += msg => BeginInvoke(async () => await HandleConflictAsync(msg));

            _btnConnect.Enabled = false;
            _txtIp.Enabled = false;
            _txtPort.Enabled = false;
            _txtBranch.Enabled = false;
            Text = $"Quản lý Kho - Chi nhánh {branch}";

            _gateway.Start();
            await ReloadGridAsync();
        }

        private async Task ReloadGridAsync()
        {
            if (_gateway == null) return;

            string currentSku = _txtSku.Text;
            List<LocalProduct> list = await _gateway.GetDanhSachHangAsync();
            _dgvProducts.DataSource = null;
            _dgvProducts.DataSource = list;

            foreach (DataGridViewRow row in _dgvProducts.Rows)
            {
                if (row.DataBoundItem is LocalProduct p && p.SKU == currentSku)
                {
                    row.Selected = true;
                    _dgvProducts.CurrentCell = row.Cells[0];
                    _selectedVersion = p.Version;
                    break;
                }
            }
        }

        private async Task HandleConflictAsync(NetMessage msg)
        {
            if (_gateway == null || string.IsNullOrEmpty(msg.DataJson)) return;

            using var doc = JsonDocument.Parse(msg.DataJson);
            var root = doc.RootElement;
            string sku = root.GetProperty("SKU").GetString() ?? "";
            string serverName = root.GetProperty("ServerName").GetString() ?? "";
            string clientName = root.GetProperty("ClientName").GetString() ?? "";
            int serverVersion = root.GetProperty("ServerVersion").GetInt32();

            var choice = MessageBox.Show(
                $"Phát hiện xung đột đổi tên cho {sku}!\n\n" +
                $"- Tên hiện tại trên Server (v{serverVersion}): \"{serverName}\"\n" +
                $"- Tên bạn đã sửa khi offline: \"{clientName}\"\n\n" +
                $"Chọn YES để ghi đè tên của bạn lên Server.\n" +
                $"Chọn NO để giữ nguyên tên trên Server.",
                "Xung đột dữ liệu (D4)",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (choice == DialogResult.Yes)
            {
                await _gateway.DoiTenHangAsync(sku, clientName, serverVersion);
                await ReloadGridAsync();
            }
            else
            {
                await ReloadGridAsync();
            }
        }
    }
}