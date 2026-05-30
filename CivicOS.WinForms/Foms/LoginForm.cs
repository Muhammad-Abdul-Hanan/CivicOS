using CivicOS.WinForms.Services;

namespace CivicOS.WinForms.Forms
{
    public partial class LoginForm : Form
    {
        private readonly ApiService _apiService;
        private readonly SyncService _syncService;

        private Panel mainPanel = new();
        private Label titleLabel = new();
        private Label subtitleLabel = new();
        private Label emailLabel = new();
        private TextBox emailBox = new();
        private Label passwordLabel = new();
        private TextBox passwordBox = new();
        private Button loginButton = new();
        private Label statusLabel = new();
        private Label offlineLabel = new();

        public LoginForm()
        {
            _apiService = new ApiService();
            _syncService = new SyncService(_apiService);
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "CivicOS — Field Control Center";
            this.Size = new Size(480, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(13, 17, 23);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            mainPanel.Size = new Size(360, 460);
            mainPanel.Location = new Point(60, 60);
            mainPanel.BackColor = Color.FromArgb(22, 27, 34);
            mainPanel.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(
                    new Pen(Color.FromArgb(48, 54, 61), 1),
                    0, 0, mainPanel.Width - 1, mainPanel.Height - 1);
            };

            titleLabel.Text = "⚠ CivicOS";
            titleLabel.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(255, 107, 53);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(100, 30);

            subtitleLabel.Text = "Field Control Center";
            subtitleLabel.Font = new Font("Segoe UI", 10);
            subtitleLabel.ForeColor = Color.FromArgb(139, 148, 158);
            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(110, 70);

            emailLabel.Text = "Email";
            emailLabel.Font = new Font("Segoe UI", 9);
            emailLabel.ForeColor = Color.FromArgb(139, 148, 158);
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(30, 120);

            emailBox.Location = new Point(30, 140);
            emailBox.Size = new Size(300, 35);
            emailBox.Font = new Font("Segoe UI", 10);
            emailBox.BackColor = Color.FromArgb(28, 33, 40);
            emailBox.ForeColor = Color.FromArgb(230, 237, 243);
            emailBox.BorderStyle = BorderStyle.FixedSingle;
            emailBox.Text = "admin@civicos.com";

            passwordLabel.Text = "Password";
            passwordLabel.Font = new Font("Segoe UI", 9);
            passwordLabel.ForeColor = Color.FromArgb(139, 148, 158);
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(30, 190);

            passwordBox.Location = new Point(30, 210);
            passwordBox.Size = new Size(300, 35);
            passwordBox.Font = new Font("Segoe UI", 10);
            passwordBox.BackColor = Color.FromArgb(28, 33, 40);
            passwordBox.ForeColor = Color.FromArgb(230, 237, 243);
            passwordBox.BorderStyle = BorderStyle.FixedSingle;
            passwordBox.PasswordChar = '●';
            passwordBox.Text = "Admin@123";

            loginButton.Text = "Sign In";
            loginButton.Location = new Point(30, 270);
            loginButton.Size = new Size(300, 45);
            loginButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            loginButton.BackColor = Color.FromArgb(255, 107, 53);
            loginButton.ForeColor = Color.White;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.Cursor = Cursors.Hand;
            loginButton.Click += LoginButton_Click;

            statusLabel.Text = string.Empty;
            statusLabel.Font = new Font("Segoe UI", 9);
            statusLabel.ForeColor = Color.FromArgb(230, 57, 70);
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(30, 330);

            offlineLabel.Text = "● Checking connectivity...";
            offlineLabel.Font = new Font("Segoe UI", 9);
            offlineLabel.ForeColor = Color.FromArgb(139, 148, 158);
            offlineLabel.AutoSize = true;
            offlineLabel.Location = new Point(30, 400);

            mainPanel.Controls.AddRange(new Control[]
            {
                titleLabel, subtitleLabel, emailLabel, emailBox,
                passwordLabel, passwordBox, loginButton, statusLabel, offlineLabel
            });

            this.Controls.Add(mainPanel);

            this.Load += async (s, e) => await CheckConnectivity();
        }

        private async Task CheckConnectivity()
        {
            bool online = await _apiService.IsOnlineAsync();
            offlineLabel.Text = online
                ? "● Online — Connected to CivicOS Server"
                : "● Offline — Will use local data";
            offlineLabel.ForeColor = online
                ? Color.FromArgb(45, 198, 83)
                : Color.FromArgb(255, 165, 0);
        }

        private async void LoginButton_Click(object? sender, EventArgs e)
        {
            loginButton.Enabled = false;
            loginButton.Text = "Signing in...";
            statusLabel.Text = string.Empty;

            var result = await _apiService.LoginAsync(emailBox.Text, passwordBox.Text);

            if (result == null)
            {
                statusLabel.Text = "Invalid email or password.";
                loginButton.Enabled = true;
                loginButton.Text = "Sign In";
                return;
            }

            if (result.Role != "Admin" && result.Role != "SuperAdmin")
            {
                statusLabel.Text = "Access denied. Admin account required.";
                loginButton.Enabled = true;
                loginButton.Text = "Sign In";
                return;
            }

            _apiService.SetToken(result.Token);

            var mainForm = new MainForm(_apiService, _syncService, result);
            mainForm.Show();
            this.Hide();
        }
    }
}