using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using zenCRM.Classes;
using zenCRM.Helpers;
using zenCRM.Models;

namespace zenCRM
{
    public partial class LoginForm : Form
    {
        private string _username;
        private string _password;

        ConnectionCheck connectionCheck = Program.connectionCheck;

        Thread connectionCheckThread = Program.connectionCheckThread;

        public LoginForm()
        {
            InitializeComponent();
            DisplayMessage("قم بتسجيل الدخول", true);
            InitializeConnectionCheck();

            InitializeDataUpdate();

        }
        private void InitializeDataUpdate()
        {
            updateDataLbl.Visible = false;
            updateDataProgressBar.Visible = false;
        }
        private void InitializeConnectionCheck()
        {
            connectionCheck.ProgressChanged += new EventHandler<ProgressChangedArgs>(OnConnectionCheckChanged);
          
        }
        private void OnConnectionCheckChanged(object sender, ProgressChangedArgs e)
        {
            // Cross thread - so you don't get the cross-threading exception
            if (this.InvokeRequired)
            {
                this.BeginInvoke((MethodInvoker)delegate
                {
                    OnConnectionCheckChanged(sender, e);
                });
                return;
            }

            // Change control
            this.connectedLbl.Text = e.Progress;
        }


        private async  void LoginBtn_Click(object sender, EventArgs e)
        {
            _username = Username.Text;
            _password = Password.Text;
            statusBar.Visible = false;
            LoginBtn.Enabled = false;
            Username.Enabled = false;
            Password.Enabled = false;

            using (var db = new DatabaseContext())
            {
                DisplayMessage("يتم تسجل الدخول... ", false);

                var progress = new Progress<string>(update =>
                {
                    DisplayMessage(update, false);

                });

                

                Boolean isLogedin = await Task.Run(() => AuthClass.LoginUser(db, _username, _password, progress));

                if (isLogedin)
                {
                    statusBar.Visible = false;
                    Username.Text = String.Empty;
                    Password.Text = String.Empty;
                    _username = String.Empty;
                    _password = String.Empty;

                    this.Close();
                    DialogResult = DialogResult.OK;
                }

                Username.Enabled = true;
                Password.Enabled = true;
                LoginBtn.Enabled = true;

            }

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.ActiveControl = Username;
            this.WindowState = FormWindowState.Minimized; this.WindowState = FormWindowState.Normal; this.Focus(); this.Show();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Program.isMin = true;
            DialogResult = DialogResult.Abort;
           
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

        private void Password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                LoginBtn.PerformClick();
        }

        protected override void WndProc(ref Message message)
        {
            if (message.Msg == SingleInstance.WM_SHOWFIRSTINSTANCE)
            {
                ShowWindow();
            }
            base.WndProc(ref message);
        }

        public void ShowWindow()
        {
            // Insert code here to make your form show itself.
            WinApi.ShowToFront(this.Handle);
            try { Program.LaunchApp(); }
            catch { }
            

        }

    }
}
