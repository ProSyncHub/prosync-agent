using Microsoft.Win32;
using ProSyncAgent.Helpers;
using ProSyncAgent.Services;
using SocketIOClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProSyncAgent
{
    public class TrayApplicationContext : ApplicationContext
    {
        private readonly NotifyIcon _trayIcon;
        private readonly System.Windows.Forms.Timer _heartbeatTimer;
        private StatusForm? _statusForm;

        private readonly System.Windows.Forms.Timer _autoLogoutTimer;
        private readonly TimeSpan _autoLogoutDuration = TimeSpan.FromHours(8) + TimeSpan.FromMinutes(30);
        private SocketIO _socket;

        public TrayApplicationContext()
        {
            StartupManager.EnableStartup();
            EventLogger.LogEvent("agent_started");

            // Initialize WebSocket client and connect
            _socket = new SocketIO(new Uri("http://localhost:5000")); // Replace with your backend URL

            _socket.OnConnected += async (sender, e) =>
            {
                Console.WriteLine("Agent connected to WebSocket server");
                _socket.EmitAsync("client-message", new[] { "Agent is now active!" });
            };

            _heartbeatTimer = new System.Windows.Forms.Timer();
            _heartbeatTimer.Interval = 2 * 60 * 1000; // 2 minutes
            _heartbeatTimer.Tick += OnHeartbeatTimerTick;
            _heartbeatTimer.Start();

            _autoLogoutTimer = new System.Windows.Forms.Timer();
            _autoLogoutTimer.Interval = (int)_autoLogoutDuration.TotalMilliseconds; // 8 hours 30 minutes
            _autoLogoutTimer.Tick += OnAutoLogoutTimerTick;
            _autoLogoutTimer.Start();

            SystemEvents.SessionSwitch += OnSessionSwitch;
            SystemEvents.PowerModeChanged += OnPowerModeChanged;
            Application.ApplicationExit += OnApplicationExit;

            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Status", null, OnStatusClicked);
            contextMenu.Items.Add("-");
            contextMenu.Items.Add("Exit", null, OnExitClicked);
            contextMenu.Items.Add("Open Popup", null, OnOpenPopupClicked);

            _trayIcon = new NotifyIcon
            {
                Icon = SystemIcons.Application,
                ContextMenuStrip = contextMenu,
                Text = "ProSync Agent",
                Visible = true
            };


            // Open the popup form with the website inside
            ProsyncInfotech popupForm = new ProsyncInfotech();
            popupForm.Show();
        }

        private void OnStatusClicked(object? sender, EventArgs e)
        {
            if (_statusForm == null || _statusForm.IsDisposed)
            {
                _statusForm = new StatusForm();
            }

            _statusForm.Show();
            _statusForm.WindowState = FormWindowState.Normal;
            _statusForm.BringToFront();
            _statusForm.Activate();
        }

        private void OnExitClicked(object? sender, EventArgs e)
        {
            EventLogger.LogEvent("agent_stopped");

            _heartbeatTimer.Stop();
            _heartbeatTimer.Tick -= OnHeartbeatTimerTick;

            _trayIcon.Visible = false;
            _trayIcon.Dispose();

            if (_statusForm != null && !_statusForm.IsDisposed)
            {
                _statusForm.Close();
                _statusForm.Dispose();
            }

            Application.Exit();
        }

        private void OnSessionSwitch(object? sender, SessionSwitchEventArgs e)
        {
            switch (e.Reason)
            {
                case SessionSwitchReason.SessionLock:
                    EventLogger.LogEvent("workstation_locked");
                    break;

                case SessionSwitchReason.SessionUnlock:
                    EventLogger.LogEvent("workstation_unlocked");
                    break;
            }
        }

        private void OnApplicationExit(object? sender, EventArgs e)
        {
            _heartbeatTimer.Stop();
            _heartbeatTimer.Tick -= OnHeartbeatTimerTick;

            SystemEvents.SessionSwitch -= OnSessionSwitch;
            SystemEvents.PowerModeChanged -= OnPowerModeChanged;
            Application.ApplicationExit -= OnApplicationExit;
        }

        private void OnPowerModeChanged(object? sender, PowerModeChangedEventArgs e)
        {
            EventLogger.LogEvent($"power_mode_changed_{e.Mode.ToString().ToLower()}");

            switch (e.Mode)
            {
                case PowerModes.Suspend:
                    EventLogger.LogEvent("system_suspend");
                    break;

                case PowerModes.Resume:
                    EventLogger.LogEvent("system_resume");
                    break;
            }
        }

        private void OnHeartbeatTimerTick(object? sender, EventArgs e)
        {
            EventLogger.LogEvent("heartbeat");
        }



        private void OnAutoLogoutTimerTick(object? sender, EventArgs e)
        {
            bool isEODSubmitted = CheckEODSubmissionStatus();

            // Send status to WebSocket server if EOD is pending
            if (!isEODSubmitted)
            {
                EventLogger.LogEvent("EOD_submission_pending");
                _socket.EmitAsync("client-message", new[] { "EOD Submission is pending" });
                MessageBox.Show("EOD Submission is mandatory before logout!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Don't proceed with logout until EOD is done
            }

            // If EOD is completed, send status to WebSocket server
            _socket.EmitAsync("client-message", new[] { "EOD Submission completed" });

            // Continue with the logout logic if required
        }

        private bool CheckEODSubmissionStatus()
        {
            // You can replace this with an actual API call or check your own submission flag.
            // For simplicity, let's assume the result is `false` if not yet submitted.

            string eodSubmissionStatusUrl = "https://yourwebsite.com/check-eod-status"; // Replace with your actual URL

            // Simulate checking if the EOD is submitted (use HttpClient or WebRequest for real API calls)
            bool eodSubmitted = false; // Replace with your actual check

            return eodSubmitted; // Return true if EOD is submitted, false if not
        }

        private void OnOpenPopupClicked(object? sender, EventArgs e)
        {
            ProsyncInfotech popupForm = new ProsyncInfotech();
            popupForm.Show();  // Show the popup form with the website
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _heartbeatTimer.Stop();
                _heartbeatTimer.Tick -= OnHeartbeatTimerTick;

                _trayIcon.Dispose();
                _statusForm?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}