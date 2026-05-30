using CivicOS.WinForms.Models;
using CivicOS.WinForms.Services;

namespace CivicOS.WinForms.Forms
{
    public partial class MainForm : Form
    {
        private readonly ApiService _apiService;
        private readonly SyncService _syncService;
        private readonly AuthResponse _currentUser;
        private List<LocalIncident> _incidents = new();
        private System.Windows.Forms.Timer _syncTimer = new();

        private Panel sidebarPanel = new();
        private Panel contentPanel = new();
        private Label brandLabel = new();
        private Label userLabel = new();
        private Label roleLabel = new();
        private Button incidentsBtn = new();
        private Button syncBtn = new();
        private Button logoutBtn = new();
        private Label statusBarLabel = new();
        private Panel headerPanel = new();
        private Label headerTitle = new();
        private Label headerSubtitle = new();
        private DataGridView incidentGrid = new();
        private Panel statsPanel = new();

        public MainForm(ApiService apiService, SyncService syncService, AuthResponse user)
        {
            _apiService = apiService;
            _syncService = syncService;
            _currentUser = user;
            BuildUI();
            SetupSyncTimer();
        }

        private void BuildUI()
        {
            this.Text = "CivicOS — Field Control Center";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(13, 17, 23);
            this.MinimumSize = new Size(1000, 650);

            BuildSidebar();
            BuildContent();
            BuildStatusBar();
        }

        private void BuildSidebar()
        {
            sidebarPanel.Size = new Size(220, this.Height);
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.BackColor = Color.FromArgb(22, 27, 34);
            sidebarPanel.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom;

            brandLabel.Text = "⚠ CivicOS";
            brandLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            brandLabel.ForeColor = Color.FromArgb(255, 107, 53);
            brandLabel.AutoSize = true;
            brandLabel.Location = new Point(20, 25);

            var divider1 = new Panel
            {
                Size = new Size(180, 1),
                Location = new Point(20, 65),
                BackColor = Color.FromArgb(48, 54, 61)
            };

            userLabel.Text = _currentUser.FullName;
            userLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            userLabel.ForeColor = Color.FromArgb(230, 237, 243);
            userLabel.AutoSize = true;
            userLabel.Location = new Point(20, 80);

            roleLabel.Text = _currentUser.Role;
            roleLabel.Font = new Font("Segoe UI", 8);
            roleLabel.ForeColor = Color.FromArgb(255, 107, 53);
            roleLabel.AutoSize = true;
            roleLabel.Location = new Point(20, 100);

            var divider2 = new Panel
            {
                Size = new Size(180, 1),
                Location = new Point(20, 125),
                BackColor = Color.FromArgb(48, 54, 61)
            };

            incidentsBtn = CreateSidebarButton("⚡  My Incidents", 145);
            incidentsBtn.BackColor = Color.FromArgb(255, 107, 53, 25);
            incidentsBtn.Click += async (s, e) => await LoadIncidents();

            syncBtn = CreateSidebarButton("↑  Sync to Server", 195);
            syncBtn.Click += async (s, e) => await SyncNow();

            logoutBtn = CreateSidebarButton("←  Logout", 580);
            logoutBtn.Click += (s, e) =>
            {
                var login = new LoginForm();
                login.Show();
                this.Close();
            };

            sidebarPanel.Controls.AddRange(new Control[]
            {
                brandLabel, divider1, userLabel, roleLabel,
                divider2, incidentsBtn, syncBtn, logoutBtn
            });

            this.Controls.Add(sidebarPanel);
        }

        private Button CreateSidebarButton(string text, int y)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(10, y),
                Size = new Size(200, 40),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(139, 148, 158),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(255, 107, 53, 20);
                btn.ForeColor = Color.FromArgb(255, 107, 53);
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.Transparent;
                btn.ForeColor = Color.FromArgb(139, 148, 158);
            };
            return btn;
        }

        private void BuildContent()
        {
            contentPanel.Location = new Point(220, 0);
            contentPanel.Size = new Size(this.Width - 220, this.Height - 30);
            contentPanel.BackColor = Color.FromArgb(13, 17, 23);
            contentPanel.Anchor = AnchorStyles.Left | AnchorStyles.Top |
                                   AnchorStyles.Right | AnchorStyles.Bottom;

            headerPanel.Location = new Point(0, 0);
            headerPanel.Size = new Size(contentPanel.Width, 80);
            headerPanel.BackColor = Color.FromArgb(13, 17, 23);
            headerPanel.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;

            headerTitle.Text = "My Assigned Incidents";
            headerTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            headerTitle.ForeColor = Color.FromArgb(230, 237, 243);
            headerTitle.AutoSize = true;
            headerTitle.Location = new Point(30, 15);

            headerSubtitle.Text = "Manage and update your assigned cases";
            headerSubtitle.Font = new Font("Segoe UI", 9);
            headerSubtitle.ForeColor = Color.FromArgb(139, 148, 158);
            headerSubtitle.AutoSize = true;
            headerSubtitle.Location = new Point(30, 45);

            headerPanel.Controls.AddRange(new Control[] { headerTitle, headerSubtitle });

            BuildStatsPanel();
            BuildGrid();

            contentPanel.Controls.AddRange(new Control[]
            {
                headerPanel, statsPanel, incidentGrid
            });

            this.Controls.Add(contentPanel);
        }

        private void BuildStatsPanel()
        {
            statsPanel.Location = new Point(30, 90);
            statsPanel.Size = new Size(900, 90);
            statsPanel.BackColor = Color.Transparent;
        }

        private void BuildGrid()
        {
            incidentGrid.Location = new Point(30, 200);
            incidentGrid.Size = new Size(contentPanel.Width - 60, contentPanel.Height - 220);
            incidentGrid.Anchor = AnchorStyles.Left | AnchorStyles.Top |
                                   AnchorStyles.Right | AnchorStyles.Bottom;
            incidentGrid.BackgroundColor = Color.FromArgb(22, 27, 34);
            incidentGrid.BorderStyle = BorderStyle.None;
            incidentGrid.RowHeadersVisible = false;
            incidentGrid.AllowUserToAddRows = false;
            incidentGrid.AllowUserToDeleteRows = false;
            incidentGrid.ReadOnly = true;
            incidentGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            incidentGrid.MultiSelect = false;
            incidentGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            incidentGrid.DefaultCellStyle.BackColor = Color.FromArgb(22, 27, 34);
            incidentGrid.DefaultCellStyle.ForeColor = Color.FromArgb(230, 237, 243);
            incidentGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 107, 53, 40);
            incidentGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(230, 237, 243);
            incidentGrid.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            incidentGrid.DefaultCellStyle.Padding = new Padding(5, 5, 5, 5);

            incidentGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 17, 23);
            incidentGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(139, 148, 158);
            incidentGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            incidentGrid.ColumnHeadersHeight = 35;
            incidentGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            incidentGrid.GridColor = Color.FromArgb(48, 54, 61);
            incidentGrid.RowTemplate.Height = 45;

            incidentGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Title",
                HeaderText = "TITLE",
                FillWeight = 25
            });
            incidentGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Category",
                HeaderText = "CATEGORY",
                FillWeight = 12
            });
            incidentGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Severity",
                HeaderText = "SEVERITY",
                FillWeight = 10
            });
            incidentGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Urgency",
                HeaderText = "URGENCY",
                FillWeight = 10
            });
            incidentGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Score",
                HeaderText = "SCORE",
                FillWeight = 8
            });
            incidentGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "STATUS",
                FillWeight = 12
            });
            incidentGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Location",
                HeaderText = "LOCATION",
                FillWeight = 15
            });
            incidentGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SyncStatus",
                HeaderText = "SYNC",
                FillWeight = 8
            });

            var updateCol = new DataGridViewButtonColumn
            {
                Name = "Update",
                HeaderText = "ACTION",
                Text = "Update",
                UseColumnTextForButtonValue = true,
                FillWeight = 10
            };
            incidentGrid.Columns.Add(updateCol);

            incidentGrid.CellClick += IncidentGrid_CellClick;
        }

        private void BuildStatusBar()
        {
            var statusBar = new Panel
            {
                Size = new Size(this.Width, 30),
                Dock = DockStyle.Bottom,
                BackColor = Color.FromArgb(22, 27, 34)
            };

            statusBarLabel = new Label
            {
                Text = "Ready",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(139, 148, 158),
                AutoSize = true,
                Location = new Point(10, 8)
            };

            statusBar.Controls.Add(statusBarLabel);
            this.Controls.Add(statusBar);
        }

        private void SetupSyncTimer()
        {
            _syncTimer.Interval = 30000;
            _syncTimer.Tick += async (s, e) => await AutoSync();
            _syncTimer.Start();
        }

        private async Task AutoSync()
        {
            bool online = await _apiService.IsOnlineAsync();
            if (online)
            {
                var result = await _syncService.SyncPendingChangesAsync();
                if (result.Synced > 0)
                {
                    SetStatus($"Auto-synced {result.Synced} pending changes.");
                    await LoadIncidents();
                }
            }
        }

        private async Task SyncNow()
        {
            bool online = await _apiService.IsOnlineAsync();
            if (!online)
            {
                MessageBox.Show("No internet connection. Changes will sync when connection returns.",
                    "Offline", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            syncBtn.Enabled = false;
            SetStatus("Syncing...");

            var result = await _syncService.SyncPendingChangesAsync();
            await LoadIncidents();

            SetStatus($"Sync complete. {result.Synced} synced, {result.Failed} failed.");
            syncBtn.Enabled = true;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await LoadIncidents();
        }

        private async Task LoadIncidents()
        {
            SetStatus("Loading incidents...");
            bool online = await _apiService.IsOnlineAsync();

            if (online)
            {
                var apiIncidents = await _apiService.GetMyIncidentsAsync();
                await _syncService.SaveIncidentsLocallyAsync(apiIncidents);
                SetStatus($"Online — {apiIncidents.Count} incidents loaded from server.");
            }
            else
            {
                SetStatus("Offline — Showing locally cached incidents.");
            }

            _incidents = await _syncService.GetLocalIncidentsAsync();
            RefreshGrid();
            RefreshStats();
        }

        private void RefreshGrid()
        {
            incidentGrid.Rows.Clear();
            foreach (var incident in _incidents.OrderByDescending(i => i.EscalationScore))
            {
                int rowIndex = incidentGrid.Rows.Add(
                    incident.Title,
                    incident.Category,
                    incident.Severity,
                    incident.UrgencyLevel,
                    incident.EscalationScore.ToString(),
                    incident.Status,
                    incident.LocationText,
                    incident.HasPendingSync ? "⏳ Pending" : "✓ Synced"
                );

                var row = incidentGrid.Rows[rowIndex];
                row.Tag = incident;

                Color severityColor = incident.Severity switch
                {
                    "Critical" => Color.FromArgb(230, 57, 70),
                    "High" => Color.FromArgb(255, 140, 0),
                    "Medium" => Color.FromArgb(255, 165, 0),
                    _ => Color.FromArgb(68, 68, 68)
                };
                row.Cells["Severity"].Style.ForeColor = severityColor;

                Color urgencyColor = incident.UrgencyLevel switch
                {
                    "Emergency" => Color.FromArgb(230, 57, 70),
                    "Urgent" => Color.FromArgb(255, 140, 0),
                    "Elevated" => Color.FromArgb(255, 165, 0),
                    _ => Color.FromArgb(139, 148, 158)
                };
                row.Cells["Urgency"].Style.ForeColor = urgencyColor;

                row.Cells["Score"].Style.ForeColor = Color.FromArgb(255, 107, 53);
                row.Cells["Score"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                if (incident.HasPendingSync)
                    row.Cells["SyncStatus"].Style.ForeColor = Color.FromArgb(255, 165, 0);
                else
                    row.Cells["SyncStatus"].Style.ForeColor = Color.FromArgb(45, 198, 83);
            }
        }

        private void RefreshStats()
        {
            statsPanel.Controls.Clear();

            var stats = new[]
            {
                ("Total", _incidents.Count.ToString(), Color.FromArgb(255, 107, 53)),
                ("Active", _incidents.Count(i => i.Status != "Resolved" && i.Status != "Closed").ToString(), Color.FromArgb(255, 165, 0)),
                ("Resolved", _incidents.Count(i => i.Status == "Resolved" || i.Status == "Closed").ToString(), Color.FromArgb(45, 198, 83)),
                ("Pending Sync", _incidents.Count(i => i.HasPendingSync).ToString(), Color.FromArgb(255, 140, 0))
            };

            int x = 0;
            foreach (var (label, value, color) in stats)
            {
                var card = new Panel
                {
                    Size = new Size(180, 80),
                    Location = new Point(x, 0),
                    BackColor = Color.FromArgb(22, 27, 34)
                };

                var valueLabel = new Label
                {
                    Text = value,
                    Font = new Font("Segoe UI", 18, FontStyle.Bold),
                    ForeColor = color,
                    AutoSize = true,
                    Location = new Point(15, 8)
                };

                var nameLabel = new Label
                {
                    Text = label.ToUpper(),
                    Font = new Font("Segoe UI", 7),
                    ForeColor = Color.FromArgb(139, 148, 158),
                    AutoSize = true,
                    Location = new Point(15, 48)
                };

                card.Controls.AddRange(new Control[] { valueLabel, nameLabel });
                statsPanel.Controls.Add(card);
                x += 190;
            }
        }

        private async void IncidentGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (incidentGrid.Columns[e.ColumnIndex].Name != "Update") return;

            var incident = incidentGrid.Rows[e.RowIndex].Tag as LocalIncident;
            if (incident == null) return;

            var updateForm = new UpdateIncidentForm(incident, _apiService, _syncService);
            updateForm.ShowDialog();
            await LoadIncidents();
        }

        private void SetStatus(string message)
        {
            if (statusBarLabel.InvokeRequired)
                statusBarLabel.Invoke(() => statusBarLabel.Text = message);
            else
                statusBarLabel.Text = message;
        }
    }
}