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

        ConnectionCheck connectionCheck;

        Thread connectionCheckThread;

        public Master()
        {
            InitializeComponent();

            Utilities.tabControl = tabControl1;

            Application.AddMessageFilter(this);

            controlsToMove.Add(this);
            controlsToMove.Add(this.panel1);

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
            connectionCheck = new ConnectionCheck();
            connectionCheck.ProgressChanged += new EventHandler<ProgressChangedArgs>(OnConnectionCheckChanged);
            connectionCheckThread = new Thread(new ThreadStart(connectionCheck.StartWork));
            connectionCheckThread.IsBackground = true;
            connectionCheckThread.Start();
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
            Program.LaunchApp();
        }
    }
}
