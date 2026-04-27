using ProSyncAgent.Helpers;
using System;
using System.Windows.Forms;

namespace ProSyncAgent
{
    public partial class ProsyncInfotech : Form
    {
        public ProsyncInfotech()
        {
            InitializeComponent();

            this.Text = "ProSync Infotech";
            this.Size = new System.Drawing.Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeWebView2();
        }

        private void InitializeWebView2()
        {
            var config = AppConfigHelper.LoadConfig();

            string deviceId = DeviceHelper.GetOrCreateDeviceId();

            string url =
                $"{config.WebAppUrl}?deviceId={Uri.EscapeDataString(deviceId)}";

            webView21.Source = new Uri(url);
        }
    }
}