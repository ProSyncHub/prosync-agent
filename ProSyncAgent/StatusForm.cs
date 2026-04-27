using System;
using System.Windows.Forms;
using ProSyncAgent.Helpers;
using ProSyncAgent.Services;

namespace ProSyncAgent
{
    public partial class StatusForm : Form
    {
        private Label lblMachineName = null!;
        private Label lblUsername = null!;
        private Label lblDeviceId = null!;
        private Label lblLogsPath = null!;
        private Label lblVersion = null!;
        private Label lblStartupEnabled = null!;
        public StatusForm()
        {
            InitializeComponent();
            this.Text = "ProSync Agent Status";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            BuildStatusUi();
            LoadStatusData();
        }

        private void BuildStatusUi()
        {
            this.Width = 760;
            this.Height = 320;

            lblMachineName = new Label { Left = 20, Top = 20, Width = 700 };
            lblUsername = new Label { Left = 20, Top = 55, Width = 700 };
            lblDeviceId = new Label { Left = 20, Top = 90, Width = 700 };
            lblLogsPath = new Label { Left = 20, Top = 125, Width = 700 };
            lblVersion = new Label { Left = 20, Top = 160, Width = 700 };
            lblStartupEnabled = new Label { Left = 20, Top = 195, Width = 700 };

            this.Controls.Add(lblMachineName);
            this.Controls.Add(lblUsername);
            this.Controls.Add(lblDeviceId);
            this.Controls.Add(lblLogsPath);
            this.Controls.Add(lblVersion);
            this.Controls.Add(lblStartupEnabled);
        }

        private void LoadStatusData()
        {
            lblMachineName.Text = $"Machine Name: {Environment.MachineName}";
            lblUsername.Text = $"Windows Username: {Environment.UserName}";
            lblDeviceId.Text = $"Device ID: {DeviceHelper.GetOrCreateDeviceId()}";
            lblLogsPath.Text = $"Logs Path: {EventLogger.DailyLogsPath}";
            lblVersion.Text = "App Version: 1.0.0";
            lblStartupEnabled.Text = $"Startup Enabled: {StartupManager.IsStartupEnabled()}";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }

            base.OnFormClosing(e);
        }
    }
}