using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using zenCRM.Helpers;

namespace zenCRM
{
    public partial class Master : Form, IMessageFilter
    {
        private int tabcount;

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;
        public const int WM_LBUTTONDOWN = 0x0201;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        private HashSet<Control> controlsToMove = new HashSet<Control>();

        ConnectionCheck connectionCheck = Program.connectionCheck;

        Thread connectionCheckThread = Program.connectionCheckThread;

        public Master()
        {
            InitializeComponent();

            Utilities.tabControl = tabControl1;

            Application.AddMessageFilter(this);

            controlsToMove.Add(this);
            controlsToMove.Add(this.panel1);

            InitializeConnectionCheck();

            InitializeDataUpdate();

            TrayMenuContext();
        }

        private void TrayMenuContext()
        {
            this.notifyIcon1.ContextMenuStrip = new System.Windows.Forms.ContextMenuStrip();
            this.notifyIcon1.ContextMenuStrip.Items.Add("فتح", null, this.open_from_notify_Click);
            this.notifyIcon1.ContextMenuStrip.Items.Add("إغلاق", null, this.close_from_notify_Click);
        }

        void open_from_notify_Click(object sender, EventArgs e)
        {
            LogoutBtn_Click(null, null);
        }

        void close_from_notify_Click(object sender, EventArgs e)
        {
            notifyIcon1.Visible = false;
            Application.Exit();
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

        //move the form
        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_LBUTTONDOWN &&
                 controlsToMove.Contains(Control.FromHandle(m.HWnd)))
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                return true;
            }
            return false;
        }

        private void BtnAddClient_Click(object sender, EventArgs e)
        {
            AddClient form = new AddClient();
            tabcount = tabcount + 1;

            form.Text += String.Format(" {0}", tabcount); //Declare text for this tab
            tabControl1.TabPages.Add(form);

        }

        private void SplitContainer1_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, this.splitContainer1.ClientRectangle, Color.FromArgb(51, 52, 69), ButtonBorderStyle.Solid);

        }

        private void BtnClientList_Click(object sender, EventArgs e)
        {

            ClientsList form = new ClientsList();
            tabcount = tabcount + 1;

            form.Text += String.Format(" {0}", tabcount); //Declare text for this tab
            tabControl1.TabPages.Add(form);

        }

        private void CheckFingerPrintBtn_Click(object sender, EventArgs e)
        {
            using (FingerPrintCheck formfp = new FingerPrintCheck(tabControl1))
            {
                formfp.ShowDialog();

            }
        }

        private void Master_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
            //e.Cancel = true;
            //this.Hide();
            //ToTray();
        }

        private void SettingsBtn_Click(object sender, EventArgs e)
        {
            using (SettingsForm form = new SettingsForm())
            {
                form.ShowDialog();

            }
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            try { Program.LaunchApp(); }
            catch { }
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
            
            if (this.Visible == true)
                WinApi.ShowToFront(this.Handle);
            else
                try { Program.LaunchApp(); }
                catch { }

        }



        private void NotifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (Program.isMin)
            {
                LogoutBtn_Click(null, null);
            }
            else
            {
                ShowWindow();
            }
        }

        private void TabControl1_FocusedChanged(object sender, EventArgs e)
        {
            renderMdiBackground();
        }

        private void renderMdiBackground()
        {
            if (this.tabControl1.TabPages.Count == 0)
            {
                pnlMdiBackground.Location = tabControl1.Location;
                pnlMdiBackground.ClientSize = tabControl1.Size;
                picMdiLogo.Width = Convert.ToInt32(pnlMdiBackground.Width * 0.2);
                picMdiLogo.Left = Convert.ToInt32(pnlMdiBackground.Width / 2 - picMdiLogo.Width / 2);
                pnlMdiBackground.BringToFront();
                pnlMdiBackground.Show();

            }
            else
            {
                pnlMdiBackground.Hide();
                pnlMdiBackground.ClientSize = tabControl1.Size;
                picMdiLogo.Width = Convert.ToInt32(pnlMdiBackground.Width * 0.2);
                picMdiLogo.Left = Convert.ToInt32(pnlMdiBackground.Width / 2 - picMdiLogo.Width / 2);
            }
        }

        private void TabControl1_Load(object sender, EventArgs e)
        {
            
        }

        private void Master_Load(object sender, EventArgs e)
        {
            renderMdiBackground();
        }

        private void TabControl1_Resize(object sender, EventArgs e)
        {
            
        }
    }
}
