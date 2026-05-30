using CivicOS.WinForms.Models;
using CivicOS.WinForms.Services;

namespace CivicOS.WinForms.Forms
{
    public partial class UpdateIncidentForm : Form
    {
        private readonly LocalIncident _incident;
        private readonly ApiService _apiService;
        private readonly SyncService _syncService;

        private ComboBox statusCombo = new();
        private TextBox noteBox = new();
        private Button saveButton = new();
        private Label titleLabel = new();
        private Label infoLabel = new();

        public UpdateIncidentForm(LocalIncident incident, ApiService apiService, SyncService syncService)
        {
            _incident = incident;
            _apiService = apiService;
            _syncService = syncService;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Update Incident";
            this.Size = new Size(480, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(13, 17, 23);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            titleLabel.Text = _incident.Title;
            titleLabel.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(230, 237, 243);
            titleLabel.Location = new Point(30, 25);
            titleLabel.Size = new Size(420, 30);

            infoLabel.Text = $"Category: {_incident.Category}  |  Severity: {_incident.Severity}  |  Score: {_incident.EscalationScore}";
            infoLabel.Font = new Font("Segoe UI", 9);
            infoLabel.ForeColor = Color.FromArgb(139, 148, 158);
            infoLabel.Location = new Point(30, 60);
            infoLabel.Size = new Size(420, 20);

            var divider = new Panel
            {
                Size = new Size(420, 1),
                Location = new Point(30, 90),
                BackColor = Color.FromArgb(48, 54, 61)
            };

            var statusLabel = new Label
            {
                Text = "New Status",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(139, 148, 158),
                AutoSize = true,
                Location = new Point(30, 110)
            };

            statusCombo.Location = new Point(30, 132);
            statusCombo.Size = new Size(420, 35);
            statusCombo.Font = new Font("Segoe UI", 10);
            statusCombo.BackColor = Color.FromArgb(28, 33, 40);
            statusCombo.ForeColor = Color.FromArgb(230, 237, 243);
            statusCombo.FlatStyle = FlatStyle.Flat;
            statusCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            statusCombo.Items.AddRange(new object[]
            {
                "Acknowledged", "InProgress", "Resolved", "Closed"
            });
            statusCombo.SelectedItem = _incident.Status;

            var noteLabel = new Label
            {
                Text = "Note",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(139, 148, 158),
                AutoSize = true,
                Location = new Point(30, 182)
            };

            noteBox.Location = new Point(30, 204);
            noteBox.Size = new Size(420, 80);
            noteBox.Font = new Font("Segoe UI", 10);
            noteBox.BackColor = Color.FromArgb(28, 33, 40);
            noteBox.ForeColor = Color.FromArgb(230, 237, 243);
            noteBox.BorderStyle = BorderStyle.FixedSingle;
            noteBox.Multiline = true;
            noteBox.PlaceholderText = "Add a note about this update...";

            saveButton.Text = "Save Update";
            saveButton.Location = new Point(30, 310);
            saveButton.Size = new Size(420, 45);
            saveButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            saveButton.BackColor = Color.FromArgb(255, 107, 53);
            saveButton.ForeColor = Color.White;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Cursor = Cursors.Hand;
            saveButton.Click += SaveButton_Click;

            this.Controls.AddRange(new Control[]
            {
                titleLabel, infoLabel, divider,
                statusLabel, statusCombo,
                noteLabel, noteBox, saveButton
            });
        }

        private async void SaveButton_Click(object? sender, EventArgs e)
        {
            if (statusCombo.SelectedItem == null)
            {
                MessageBox.Show("Please select a status.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            saveButton.Enabled = false;
            saveButton.Text = "Saving...";

            string newStatus = statusCombo.SelectedItem.ToString()!;
            string note = noteBox.Text;

            bool online = await _apiService.IsOnlineAsync();

            if (online)
            {
                bool success = await _apiService.UpdateStatusAsync(
                    _incident.RemoteId, newStatus, note);

                if (success)
                {
                    MessageBox.Show("Incident updated successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    var queue = MessageBox.Show(
                        "Update failed. Save offline and sync later?",
                        "Failed", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (queue == DialogResult.Yes)
                    {
                        await _syncService.QueueOfflineUpdateAsync(
                            _incident.LocalId, newStatus, note);
                        MessageBox.Show("Saved offline. Will sync when connection returns.",
                            "Queued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                }
            }
            else
            {
                await _syncService.QueueOfflineUpdateAsync(
                    _incident.LocalId, newStatus, note);
                MessageBox.Show(
                    "You are offline. Update saved locally and will sync when internet returns.",
                    "Saved Offline", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }

            saveButton.Enabled = true;
            saveButton.Text = "Save Update";
        }
    }
}