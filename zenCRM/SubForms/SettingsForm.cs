using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using zenCRM.Helpers;

namespace zenCRM
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            InitializeSettings();
        }
        private void InitializeSettings()
        {
            statusBar.Visible = false;
            serverAddressTb.Text = Properties.Settings.Default.ServerAddress;
            IdelTimeoutTb.Text = Properties.Settings.Default.LogoutTimeOut.ToString();
        }
        private void LoginBtn_Click(object sender, EventArgs e)
        {
            statusBar.Visible = false;
            try
            {
                Properties.Settings.Default.ServerAddress = serverAddressTb.Text;
                Properties.Settings.Default.LogoutTimeOut = Int32.Parse(IdelTimeoutTb.Text);
                Properties.Settings.Default.Save();
                DisplayMessage("تم حفظ الاعدادات!", true);
            }
            catch (Exception ex)
            {
                DisplayMessage(ex.Message, false);
            }

        }

        private void DisplayMessage(string message, bool normalMessage)
        {
            try
            {
                Utilities.ShowStatusBar(message, statusBar, normalMessage);
            }
            catch (Exception ex)
            {
                Utilities.ShowStatusBar(ex.Message, statusBar, false);
            }
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
