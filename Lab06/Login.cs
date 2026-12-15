using System.Net;
using System.Net.Sockets;

namespace ClientKhoHang
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;
            chkShowPassword.Checked = false;
            lblError.Text = string.Empty;
            lblError.Visible = false;
            this.AcceptButton = btnLogin;
            this.ActiveControl = txtServerIP;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void ShowError(string message)
        {
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Text = message;
            lblError.Visible = true;
        }

        private bool ValidateInput()
        {
            lblError.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(txtServerIP.Text))
            {
                ShowError("Vui lòng nhập địa chỉ IP Server.");
                txtServerIP.Focus();
                return false;
            }

            string ip = txtServerIP.Text.Trim();
            if (ip.Split('.').Length != 4 ||
                !IPAddress.TryParse(ip, out IPAddress? address) ||
                address.AddressFamily != AddressFamily.InterNetwork)
            {
                ShowError("Địa chỉ IPv4 không hợp lệ.");
                txtServerIP.Focus();
                return false;
            }

            if (nudPort.Value < 1 || nudPort.Value > 65535)
            {
                ShowError("Port phải nằm trong khoảng 1 - 65535.");
                nudPort.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowError("Vui lòng nhập tên đăng nhập.");
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                ShowError("Vui lòng nhập mật khẩu.");
                txtPassword.Focus();
                return false;
            }
            return true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;
            using var main = new MainForm();
            this.Hide();
            try
            {
                main.ShowDialog();
            }
            finally
            {
                txtPassword.Clear();
                this.Show();
            }
        }
    }
}
